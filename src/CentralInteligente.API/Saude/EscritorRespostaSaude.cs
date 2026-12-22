using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace CentralInteligente.API.Saude;

public static class EscritorRespostaSaude
{
    public static Task EscreverAsync(HttpContext contexto, HealthReport relatorio)
    {
        var resposta = new
        {
            status = relatorio.Status.ToString(),
            duracaoMs = (long)relatorio.TotalDuration.TotalMilliseconds,
            verificacoes = relatorio.Entries.Select(e => new
            {
                nome = e.Key,
                status = e.Value.Status.ToString(),
                descricao = e.Value.Description,
                duracaoMs = (long)e.Value.Duration.TotalMilliseconds
            })
        };

        return contexto.Response.WriteAsJsonAsync(resposta);
    }
}