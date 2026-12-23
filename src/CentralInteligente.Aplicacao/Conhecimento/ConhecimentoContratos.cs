using CentralInteligente.Aplicacao.Comum;
using CentralInteligente.Dominio.Comum;
using CentralInteligente.Dominio.Conhecimento;
using CentralInteligente.Aplicacao.IA;

namespace CentralInteligente.Aplicacao.Conhecimento;

public interface IRepositorioConhecimento
{
    Task AdicionarAsync(ArtigoConhecimento artigo, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ArtigoConhecimento>> ListarAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ArtigoConhecimento>> BuscarRelevantesAsync(string consulta, int limite = 3, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ArtigoConhecimento>> BuscarPorVetorAsync(float[] vetorConsulta, int limite = 3, CancellationToken cancellationToken = default);
}

public sealed record CriarArtigoRequisicao(
    string Titulo,
    string Conteudo,
    string Categoria);

public sealed record ArtigoResposta(
    Guid Id,
    Guid EmpresaId,
    string Titulo,
    string Conteudo,
    string Categoria,
    bool Ativo,
    DateTimeOffset CriadoEmUtc)
{
    public static ArtigoResposta DeEntidade(ArtigoConhecimento artigo) => new(
        artigo.Id,
        artigo.EmpresaId,
        artigo.Titulo,
        artigo.Conteudo,
        artigo.Categoria,
        artigo.Ativo,
        artigo.CriadoEmUtc);
}

public sealed class CriarArtigoCasoDeUso(
    IRepositorioConhecimento repositorio,
    IProvedorEmbedding provedorEmbedding,
    IContextoTenant contextoTenant,
    IUnidadeDeTrabalho unidadeDeTrabalho)
{
    public async Task<ArtigoResposta> ExecutarAsync(
        CriarArtigoRequisicao requisicao,
        CancellationToken cancellationToken = default)
    {
        var empresaId = contextoTenant.EmpresaId
            ?? throw new ExcecaoDeDominio("Empresa não identificada no token.");

        var artigo = ArtigoConhecimento.Criar(
            empresaId,
            requisicao.Titulo,
            requisicao.Conteudo,
            requisicao.Categoria);

        var textoParaVetor = $"{artigo.Titulo}\n{artigo.Categoria}\n{artigo.Conteudo}";
        var embedding = await provedorEmbedding.GerarAsync(textoParaVetor, cancellationToken);
        artigo.DefinirEmbedding(embedding);

        await repositorio.AdicionarAsync(artigo, cancellationToken);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return ArtigoResposta.DeEntidade(artigo);
    }
}