using System.Text;
using CentralInteligente.Aplicacao.Chamados;
using CentralInteligente.Aplicacao.Conhecimento;
using CentralInteligente.Dominio.Comum;

namespace CentralInteligente.Aplicacao.IA;

public sealed class AgenteSuporteCasoDeUso(
    IProvedorLlm provedorLlm,
    IRepositorioConhecimento repositorioConhecimento,
    IRepositorioChamados repositorioChamados, IProvedorEmbedding provedorEmbedding)
{
    private const int MaximoPassos = 4; // Guardrail contra loop infinito

    private const string InstrucaoSistema = """
        Você é o assistente virtual oficial da Central Inteligente.
        Regras obrigatórias:
        1. Sempre use a ferramenta 'buscar_base_conhecimento' para dúvidas de procedimentos, manuais ou políticas da empresa.
        2. Sempre use 'consultar_chamado_por_protocolo' quando o usuário mencionar um protocolo (ex.: CH-2026-XXXXXX).
        3. Nunca invente informações. Se não encontrar na base de conhecimento, diga claramente que não encontrou e sugira abrir um chamado.
        4. Sempre cite o título dos artigos consultados na sua resposta.
        5. Responda em português do Brasil de forma clara e objetiva.
        """;

    private static readonly DefinicaoFerramenta[] Ferramentas =
    [
        new(
            "buscar_base_conhecimento",
            "Busca artigos e manuais na base de conhecimento da empresa do usuário.",
            "consulta",
            "Termos ou frase resumida da dúvida do usuário."),
        new(
            "consultar_chamado_por_protocolo",
            "Consulta o status, prioridade e prazo de SLA de um chamado específico pelo protocolo.",
            "protocolo",
            "Código do protocolo no formato CH-AAAA-XXXXXX.")
    ];

    public async Task<RespostaAgente> ExecutarAsync(
        PerguntaAgenteRequisicao requisicao,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(requisicao.Pergunta))
            throw new ExcecaoDeDominio("A pergunta é obrigatória.");

        var historico = new List<MensagemAgente>
        {
            new("user", requisicao.Pergunta.Trim())
        };

        var fontes = new List<FonteCitada>();
        var ferramentasUsadas = new List<string>();

        for (var passo = 0; passo < MaximoPassos; passo++)
        {
            var respostaLlm = await provedorLlm.GerarAsync(
                InstrucaoSistema,
                historico,
                Ferramentas,
                cancellationToken);

            // Se o LLM não pediu ferramenta, temos a resposta final!
            if (respostaLlm.ChamadaFerramenta is null)
            {
                return new RespostaAgente(
                    respostaLlm.TextoFinal ?? "Não foi possível gerar uma resposta.",
                    fontes.DistinctBy(f => f.ArtigoId).ToList(),
                    ferramentasUsadas);
            }

            var chamada = respostaLlm.ChamadaFerramenta;
            ferramentasUsadas.Add($"{chamada.Nome}({chamada.Argumento})");
            
            historico.Add(new MensagemAgente("model", chamada.Argumento, chamada.Nome, chamada.AssinaturaPensamento));
            var resultadoFerramenta = await ExecutarFerramentaAsync(chamada, fontes, cancellationToken);
            historico.Add(new MensagemAgente("tool", resultadoFerramenta, chamada.Nome));
        }

        return new RespostaAgente(
            "O agente atingiu o limite máximo de passos sem concluir a resposta. Por favor, reformule sua pergunta ou abra um chamado.",
            fontes.DistinctBy(f => f.ArtigoId).ToList(),
            ferramentasUsadas);
    }

        private async Task<string> ExecutarFerramentaAsync(
        ChamadaFerramenta chamada,
        List<FonteCitada> fontes,
        CancellationToken cancellationToken)
    {
        if (chamada.Nome == "buscar_base_conhecimento")
        {
            var vetorConsulta = await provedorEmbedding.GerarAsync(chamada.Argumento, cancellationToken);
            var artigos = await repositorioConhecimento.BuscarPorVetorAsync(
                vetorConsulta, limite: 3, cancellationToken);

            // Fallback híbrido para artigos antigos que ainda não têm embedding
            if (artigos.Count == 0)
            {
                artigos = await repositorioConhecimento.BuscarRelevantesAsync(
                    chamada.Argumento, limite: 3, cancellationToken);
            }

            if (artigos.Count == 0)
                return "Nenhum artigo encontrado na base de conhecimento desta empresa.";

            var sb = new StringBuilder();
            foreach (var artigo in artigos)
            {
                fontes.Add(new FonteCitada(artigo.Id, artigo.Titulo, artigo.Categoria));
                sb.AppendLine($"[Fonte: {artigo.Titulo} | Categoria: {artigo.Categoria}]");
                sb.AppendLine(artigo.Conteudo);
                sb.AppendLine("---");
            }
            return sb.ToString();
        }

        if (chamada.Nome == "consultar_chamado_por_protocolo")
        {
            var chamado = await repositorioChamados.ObterPorProtocoloAsync(chamada.Argumento, cancellationToken);
            if (chamado is null)
                return $"Chamado '{chamada.Argumento}' não encontrado para esta empresa.";

            return $"Protocolo: {chamado.Protocolo.Codigo} | Título: {chamado.Titulo} | Status: {chamado.Status} | Prioridade: {chamado.Prioridade} | Prazo SLA: {chamado.PrazoResolucaoUtc:dd/MM/yyyy HH:mm} UTC | SLA Violado: {chamado.SlaResolucaoViolado(DateTimeOffset.UtcNow)}";
        }

        return $"Ferramenta '{chamada.Nome}' não reconhecida.";
    }
}