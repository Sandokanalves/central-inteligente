namespace CentralInteligente.Aplicacao.Chamados;

public sealed record ChamadoAbertoEvento(
    Guid ChamadoId,
    Guid EmpresaId,
    string Protocolo,
    string Titulo,
    string Prioridade,
    DateTimeOffset PrazoResolucaoUtc);