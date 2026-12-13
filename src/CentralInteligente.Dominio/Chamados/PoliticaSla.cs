namespace CentralInteligente.Dominio.Chamados;

public sealed record PrazoSla(
    DateTimeOffset PrazoPrimeiraRespostaUtc,
    DateTimeOffset PrazoResolucaoUtc);

public static class PoliticaSla
{
    public static PrazoSla Calcular(PrioridadeChamado prioridade, DateTimeOffset aberturaUtc)
    {
        var (horasResposta, horasResolucao) = prioridade switch
        {
            PrioridadeChamado.Critica => (1, 4),
            PrioridadeChamado.Alta => (2, 8),
            PrioridadeChamado.Media => (4, 24),
            PrioridadeChamado.Baixa => (8, 72),
            _ => (4, 24)
        };

        return new PrazoSla(
            aberturaUtc.AddHours(horasResposta),
            aberturaUtc.AddHours(horasResolucao));
    }
}