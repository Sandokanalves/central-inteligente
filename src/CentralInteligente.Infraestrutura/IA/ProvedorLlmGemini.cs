using System.Net.Http.Json;
using System.Text.Json;
using CentralInteligente.Aplicacao.IA;

namespace CentralInteligente.Infraestrutura.IA;

public sealed class ProvedorLlmGemini(HttpClient httpClient, string apiKey, string modelo) : IProvedorLlm
{
    public async Task<RespostaLlm> GerarAsync(
        string instrucaoSistema,
        IReadOnlyList<MensagemAgente> historico,
        IReadOnlyList<DefinicaoFerramenta> ferramentas,
        CancellationToken cancellationToken = default)
    {
        var mapaParametros = ferramentas.ToDictionary(f => f.Nome, f => f.NomeParametro);

        var contents = historico.Select<MensagemAgente, object>(m =>
        {
                        if (m.Papel == "model" && m.NomeFerramenta is not null)
            {
                var param = mapaParametros.GetValueOrDefault(m.NomeFerramenta, "consulta");
                var parte = new Dictionary<string, object>
                {
                    ["functionCall"] = new
                    {
                        name = m.NomeFerramenta,
                        args = new Dictionary<string, string> { [param] = m.Conteudo }
                    }
                };

                if (!string.IsNullOrWhiteSpace(m.AssinaturaPensamento))
                    parte["thoughtSignature"] = m.AssinaturaPensamento;

                return new
                {
                    role = "model",
                    parts = new object[] { parte }
                };
            }

            if (m.Papel == "tool" && m.NomeFerramenta is not null)
            {
                return new
                {
                    role = "user",
                    parts = new object[]
                    {
                        new
                        {
                            functionResponse = new
                            {
                                name = m.NomeFerramenta,
                                response = new { resultado = m.Conteudo }
                            }
                        }
                    }
                };
            }

            return new
            {
                role = m.Papel == "user" ? "user" : "model",
                parts = new object[] { new { text = m.Conteudo } }
            };
        }).ToArray();

        var declaracoes = ferramentas.Select(f => new
        {
            name = f.Nome,
            description = f.Descricao,
            parameters = new
            {
                type = "OBJECT",
                properties = new Dictionary<string, object>
                {
                    [f.NomeParametro] = new { type = "STRING", description = f.DescricaoParametro }
                },
                required = new[] { f.NomeParametro }
            }
        }).ToArray();

        var payload = new
        {
            system_instruction = new { parts = new[] { new { text = instrucaoSistema } } },
            contents,
            tools = new[] { new { function_declarations = declaracoes } }
        };

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{modelo}:generateContent";
        using var requisicao = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = JsonContent.Create(payload)
        };
        requisicao.Headers.Add("x-goog-api-key", apiKey);

        using var resposta = await httpClient.SendAsync(requisicao, cancellationToken);
        var corpo = await resposta.Content.ReadAsStringAsync(cancellationToken);

        if (!resposta.IsSuccessStatusCode)
            throw new InvalidOperationException($"Erro ao chamar Gemini API ({(int)resposta.StatusCode}): {corpo}");

        using var doc = JsonDocument.Parse(corpo);
        var parts = doc.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts");

        foreach (var part in parts.EnumerateArray())
        {
            if (part.TryGetProperty("functionCall", out var fc))
            {
                var nome = fc.GetProperty("name").GetString()!;
                var argumento = fc.TryGetProperty("args", out var args)
                    ? args.EnumerateObject().FirstOrDefault().Value.GetString() ?? string.Empty
                    : string.Empty;
                var assinatura = part.TryGetProperty("thoughtSignature", out var sig)
                    ? sig.GetString()
                    : null;

                return new RespostaLlm(null, new ChamadaFerramenta(nome, argumento, assinatura));
            }
        }

        string? texto = null;
        foreach (var part in parts.EnumerateArray())
        {
            var ehPensamento = part.TryGetProperty("thought", out var th) && th.ValueKind == JsonValueKind.True;
            if (!ehPensamento && part.TryGetProperty("text", out var t))
            {
                texto = t.GetString();
                break;
            }
        }

        return new RespostaLlm(texto, null);
        
    }
}