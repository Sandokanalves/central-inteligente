namespace CentralInteligente.API.Middlewares;

public sealed class CorrelationIdMiddleware(
    RequestDelegate proximo,
    ILogger<CorrelationIdMiddleware> logger)
{
    public const string NomeHeader = "X-Correlation-Id";

    public async Task InvokeAsync(HttpContext contexto)
    {
        var correlationId = ObterOuGerar(contexto);

        contexto.Response.OnStarting(() =>
        {
            contexto.Response.Headers[NomeHeader] = correlationId;
            return Task.CompletedTask;
        });

        using (logger.BeginScope(new Dictionary<string, object> { ["CorrelationId"] = correlationId }))
        {
            await proximo(contexto);
        }
    }

    private static string ObterOuGerar(HttpContext contexto)
    {
        var recebido = contexto.Request.Headers[NomeHeader].FirstOrDefault();

        return EhValido(recebido)
            ? recebido!
            : Guid.CreateVersion7().ToString("N");
    }

    private static bool EhValido(string? valor) =>
        !string.IsNullOrWhiteSpace(valor)
        && valor.Length <= 64
        && valor.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_');
}