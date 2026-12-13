using CentralInteligente.Aplicacao.Comum;
using CentralInteligente.Dominio.Chamados;
using CentralInteligente.Dominio.Comum;

namespace CentralInteligente.Aplicacao.Chamados;

public sealed class AbrirChamadoCasoDeUso(
    IRepositorioChamados repositorio,
    IContextoTenant contextoTenant,
    IUnidadeDeTrabalho unidadeDeTrabalho)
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

        return ChamadoResposta.DeEntidade(chamado);
    }
}

public sealed class AlterarStatusChamadoCasoDeUso(
    IRepositorioChamados repositorio,
    IUnidadeDeTrabalho unidadeDeTrabalho)
{
    public async Task<ChamadoResposta> IniciarAtendimentoAsync(
        Guid chamadoId,
        Guid responsavelId,
        CancellationToken cancellationToken = default)
    {
        var chamado = await ObterOuFalharAsync(chamadoId, cancellationToken);
        chamado.IniciarAtendimento(responsavelId, DateTimeOffset.UtcNow);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
        return ChamadoResposta.DeEntidade(chamado);
    }

    public async Task<ChamadoResposta> ResolverAsync(
        Guid chamadoId,
        CancellationToken cancellationToken = default)
    {
        var chamado = await ObterOuFalharAsync(chamadoId, cancellationToken);
        chamado.Resolver(DateTimeOffset.UtcNow);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
        return ChamadoResposta.DeEntidade(chamado);
    }

    public async Task<ChamadoResposta> ReabrirAsync(
        Guid chamadoId,
        CancellationToken cancellationToken = default)
    {
        var chamado = await ObterOuFalharAsync(chamadoId, cancellationToken);
        chamado.Reabrir(DateTimeOffset.UtcNow);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
        return ChamadoResposta.DeEntidade(chamado);
    }

    public async Task<ChamadoResposta> CancelarAsync(
        Guid chamadoId,
        CancellationToken cancellationToken = default)
    {
        var chamado = await ObterOuFalharAsync(chamadoId, cancellationToken);
        chamado.Cancelar();
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
        return ChamadoResposta.DeEntidade(chamado);
    }

    private async Task<Chamado> ObterOuFalharAsync(Guid chamadoId, CancellationToken cancellationToken) =>
        await repositorio.ObterPorIdAsync(chamadoId, cancellationToken)
            ?? throw new ExcecaoDeDominio("Chamado não encontrado.");
}