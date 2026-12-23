namespace CentralInteligente.Aplicacao.IA;

public sealed record MensagemAgente(
    string Papel, // "user", "model" ou "tool"
    string Conteudo,
    string? NomeFerramenta = null,
    string? AssinaturaPensamento = null);

public sealed record DefinicaoFerramenta(
    string Nome,
    string Descricao,
    string NomeParametro,
    string DescricaoParametro);

public sealed record ChamadaFerramenta(
    string Nome,
    string Argumento,
    string? AssinaturaPensamento = null);

public sealed record RespostaLlm(
    string? TextoFinal,
    ChamadaFerramenta? ChamadaFerramenta);

public interface IProvedorLlm
{
    Task<RespostaLlm> GerarAsync(
        string instrucaoSistema,
        IReadOnlyList<MensagemAgente> historico,
        IReadOnlyList<DefinicaoFerramenta> ferramentas,
        CancellationToken cancellationToken = default);
}

public sealed record PerguntaAgenteRequisicao(string Pergunta);

public sealed record FonteCitada(
    Guid ArtigoId,
    string Titulo,
    string Categoria);

public sealed record RespostaAgente(
    string Resposta,
    IReadOnlyList<FonteCitada> Fontes,
    IReadOnlyList<string> FerramentasUsadas);

public interface IProvedorEmbedding
{
    Task<float[]> GerarAsync(string texto, CancellationToken cancellationToken = default);
}