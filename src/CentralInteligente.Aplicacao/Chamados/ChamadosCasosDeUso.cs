using CentralInteligente.Aplicacao.Comum;
using CentralInteligente.Dominio.Chamados;
using CentralInteligente.Dominio.Comum;

namespace CentralInteligente.Aplicacao.Chamados;

public sealed class AbrirChamadoCasoDeUso(
    IRepositorioChamados repositorio,
    IContextoTenant contextoTenant,
    IUnidadeDeTrabalho unidadeDeTrabalho, IServicoCache cache, IPublicadorEventos publicador)
{
    public async Task<ChamadoResposta> ExecutarAsync(
        AbrirChamadoRequisicao requisicao,
        CancellationToken cancellationToken = default)
    {
        var empresaId = contextoTenant.EmpresaId
            ?? throw new ExcecaoDeDominio("Empresa não identificada no token.");

        var chamado = Chamado.Abrir(
            empresaId,
            requisicao.Titulo,
            requisicao.Descricao,
            requisicao.Prioridade,
            DateTimeOffset.UtcNow);

        await repositorio.AdicionarAsync(chamado, cancellationToken);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
        await cache.RemoverAsync(ListarChamadosCasoDeUso.ChaveCacheLista(chamado.EmpresaId), cancellationToken);
        await publicador.PublicarAsync(
        "chamado.aberto",
        new ChamadoAbertoEvento(
        chamado.Id,
        chamado.EmpresaId,
        chamado.Protocolo.Codigo,
        chamado.Titulo,
        chamado.Prioridade.ToString(),
        chamado.PrazoResolucaoUtc),
        cancellationToken);

        return ChamadoResposta.DeEntidade(chamado);
    }
}

public sealed class AlterarStatusChamadoCasoDeUso(
    IRepositorioChamados repositorio,
    IUnidadeDeTrabalho unidadeDeTrabalho, IServicoCache cache)
{
    public async Task<ChamadoResposta> IniciarAtendimentoAsync(
        Guid chamadoId,
        Guid responsavelId,
        CancellationToken cancellationToken = default)
    {
        var chamado = await ObterOuFalharAsync(chamadoId, cancellationToken);
        chamado.IniciarAtendimento(responsavelId, DateTimeOffset.UtcNow);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
        await cache.RemoverAsync(ListarChamadosCasoDeUso.ChaveCacheLista(chamado.EmpresaId), cancellationToken);
        return ChamadoResposta.DeEntidade(chamado);
    }

    public async Task<ChamadoResposta> ResolverAsync(
        Guid chamadoId,
        CancellationToken cancellationToken = default)
    {
        var chamado = await ObterOuFalharAsync(chamadoId, cancellationToken);
        chamado.Resolver(DateTimeOffset.UtcNow);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
        await cache.RemoverAsync(ListarChamadosCasoDeUso.ChaveCacheLista(chamado.EmpresaId), cancellationToken);
        return ChamadoResposta.DeEntidade(chamado);
    }

    public async Task<ChamadoResposta> ReabrirAsync(
        Guid chamadoId,
        CancellationToken cancellationToken = default)
    {
        var chamado = await ObterOuFalharAsync(chamadoId, cancellationToken);
        chamado.Reabrir(DateTimeOffset.UtcNow);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
        await cache.RemoverAsync(ListarChamadosCasoDeUso.ChaveCacheLista(chamado.EmpresaId), cancellationToken);
        return ChamadoResposta.DeEntidade(chamado);
    }

    public async Task<ChamadoResposta> CancelarAsync(
        Guid chamadoId, 
        CancellationToken cancellationToken = default)
    {
        var chamado = await ObterOuFalharAsync(chamadoId, cancellationToken);
        chamado.Cancelar();
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
        await cache.RemoverAsync(ListarChamadosCasoDeUso.ChaveCacheLista(chamado.EmpresaId), cancellationToken);
        return ChamadoResposta.DeEntidade(chamado);
    }

    private async Task<Chamado> ObterOuFalharAsync(Guid chamadoId, CancellationToken cancellationToken) =>
        await repositorio.ObterPorIdAsync(chamadoId, cancellationToken)
            ?? throw new ExcecaoDeDominio("Chamado não encontrado.");
}

public sealed class ListarChamadosCasoDeUso(
    IRepositorioChamados repositorio,
    IContextoTenant contextoTenant,
    IServicoCache cache)
{
    public static string ChaveCacheLista(Guid empresaId) => $"tenant:{empresaId}:chamados:lista";

    public async Task<IReadOnlyList<ChamadoResposta>> ExecutarAsync(
        StatusChamado? status = null,
        CancellationToken cancellationToken = default)
    {
        var empresaId = contextoTenant.EmpresaId
            ?? throw new ExcecaoDeDominio("Empresa não identificada no token.");

        var chave = ChaveCacheLista(empresaId);

        // 1. Cache Hit: só usa cache na listagem geral (sem filtro de status)
        if (status is null)
        {
            var emCache = await cache.ObterAsync<IReadOnlyList<ChamadoResposta>>(chave, cancellationToken);
            if (emCache is not null)
                return emCache;
        }

        // 2. Cache Miss: busca no PostgreSQL
        var chamados = await repositorio.ListarAsync(status, cancellationToken);
        var resposta = chamados.Select(ChamadoResposta.DeEntidade).ToList();

        // 3. Grava no Redis com TTL de 2 minutos
        if (status is null)
            await cache.DefinirAsync(chave, resposta, TimeSpan.FromMinutes(2), cancellationToken);

        return resposta;
    }
}