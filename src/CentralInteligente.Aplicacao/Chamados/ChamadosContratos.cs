using CentralInteligente.Dominio.Chamados;

namespace CentralInteligente.Aplicacao.Chamados;

public interface IRepositorioChamados
{
    Task AdicionarAsync(Chamado chamado, CancellationToken cancellationToken = default);
    Task<Chamado?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Chamado>> ListarAsync(StatusChamado? status = null, CancellationToken cancellationToken = default);
    Task<Chamado?> ObterPorProtocoloAsync(string protocolo, CancellationToken cancellationToken = default);
}

public sealed record AbrirChamadoRequisicao(
    string Titulo,
    string Descricao,
    PrioridadeChamado Prioridade);

public sealed record ChamadoResposta(
    Guid Id,
    Guid EmpresaId,
    string Protocolo,
    string Titulo,
    string Descricao,
    string Status,
    string Prioridade,
    Guid? ResponsavelId,
    DateTimeOffset CriadoEmUtc,
    DateTimeOffset? ResolvidoEmUtc,
    DateTimeOffset PrazoPrimeiraRespostaUtc,
    DateTimeOffset PrazoResolucaoUtc,
    DateTimeOffset? PrimeiroAtendimentoEmUtc,
    bool SlaResolucaoViolado)
{
    public static ChamadoResposta DeEntidade(Chamado chamado) => new(
        chamado.Id,
        chamado.EmpresaId,
        chamado.Protocolo.Codigo,
        chamado.Titulo,
        chamado.Descricao,
        chamado.Status.ToString(),
        chamado.Prioridade.ToString(),
        chamado.ResponsavelId,
        chamado.CriadoEmUtc,
        chamado.ResolvidoEmUtc,
        chamado.PrazoPrimeiraRespostaUtc,
        chamado.PrazoResolucaoUtc,
        chamado.PrimeiroAtendimentoEmUtc,
        chamado.SlaResolucaoViolado(DateTimeOffset.UtcNow));
}