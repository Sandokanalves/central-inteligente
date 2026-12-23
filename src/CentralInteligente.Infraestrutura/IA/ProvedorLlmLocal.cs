using System.Text.RegularExpressions;
using CentralInteligente.Aplicacao.IA;

namespace CentralInteligente.Infraestrutura.IA;

public sealed partial class ProvedorLlmLocal : IProvedorLlm
{
    public Task<RespostaLlm> GerarAsync(
        string instrucaoSistema,
        IReadOnlyList<MensagemAgente> historico,
        IReadOnlyList<DefinicaoFerramenta> ferramentas,
        CancellationToken cancellationToken = default)
    {
        var ultimaFerramenta = historico.LastOrDefault(m => m.Papel == "tool");

        // Passo 1: decide qual ferramenta chamar
        if (ultimaFerramenta is null)
        {
            var pergunta = historico.First(m => m.Papel == "user").Conteudo;
            var matchProtocolo = RegexProtocolo().Match(pergunta);

            if (matchProtocolo.Success)
                return Task.FromResult(new RespostaLlm(null, new ChamadaFerramenta("consultar_chamado_por_protocolo", matchProtocolo.Value)));

            return Task.FromResult(new RespostaLlm(null, new ChamadaFerramenta("buscar_base_conhecimento", pergunta)));
        }

        // Passo 2: devolve a resposta baseada no retorno da ferramenta
        return Task.FromResult(new RespostaLlm(
            $"Com base nos dados consultados da sua empresa:\n{ultimaFerramenta.Conteudo}",
            null));
    }

    [GeneratedRegex(@"CH-\d{4}-[A-Z0-9]{6}", RegexOptions.IgnoreCase)]
    private static partial Regex RegexProtocolo();
}