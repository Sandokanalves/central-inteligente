using CentralInteligente.Dominio.Comum;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CentralInteligente.API.Middlewares;

public sealed class TratadorExcecoesGlobal(ILogger<TratadorExcecoesGlobal> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, titulo, detalhe) = exception switch
        {
            ExcecaoDeDominio ex => (
                StatusCodes.Status400BadRequest,
                "Regra de negócio violada",
                ex.Message),
            _ => (
                StatusCodes.Status500InternalServerError,
                "Erro interno no servidor",
                "Ocorreu um erro inesperado. Tente novamente mais tarde.")
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Erro inesperado em {Path}", httpContext.Request.Path);

        httpContext.Response.StatusCode = statusCode;

        var problema = new ProblemDetails
        {
            Status = statusCode,
            Title = titulo,
            Detail = detalhe,
            Instance = httpContext.Request.Path
        };

        await httpContext.Response.WriteAsJsonAsync(problema, cancellationToken);
        return true;
    }
}