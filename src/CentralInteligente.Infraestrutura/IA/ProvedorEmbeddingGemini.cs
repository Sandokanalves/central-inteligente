using System.Net.Http.Json;
using System.Text.Json;
using CentralInteligente.Aplicacao.IA;

namespace CentralInteligente.Infraestrutura.IA;

public sealed class ProvedorEmbeddingGemini(HttpClient httpClient, string apiKey) : IProvedorEmbedding
{
    public const int Dimensoes = 768;

    public async Task<float[]> GerarAsync(string texto, CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            model = "models/gemini-embedding-001",
            content = new { parts = new[] { new { text = texto } } },
            outputDimensionality = Dimensoes
        };

        const string url = "https://generativelanguage.googleapis.com/v1beta/models/gemini-embedding-001:embedContent";
        using var requisicao = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = JsonContent.Create(payload)
        };
        requisicao.Headers.Add("x-goog-api-key", apiKey);

        using var resposta = await httpClient.SendAsync(requisicao, cancellationToken);
        var corpo = await resposta.Content.ReadAsStringAsync(cancellationToken);

        if (!resposta.IsSuccessStatusCode)
            throw new InvalidOperationException($"Erro ao gerar embedding Gemini ({(int)resposta.StatusCode}): {corpo}");

        using var doc = JsonDocument.Parse(corpo);
        var valores = doc.RootElement
            .GetProperty("embedding")
            .GetProperty("values")
            .EnumerateArray()
            .Select(v => v.GetSingle())
            .ToArray();

        return valores;
    }
}