using CentralInteligente.Aplicacao.Empresas;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CentralInteligente.API.Endpoints;

public static class EmpresasEndpoints
{
    public static IEndpointRouteBuilder MapEndpointsEmpresas(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/empresas")
            .WithTags("Empresas");

        grupo.MapPost("/", CriarAsync)
            .WithName("CriarEmpresa");

        grupo.MapGet("/", ListarAsync)
            .WithName("ListarEmpresas");

        grupo.MapGet("/{id:guid}", ObterPorIdAsync)
            .WithName("ObterEmpresaPorId");

        return app;
    }

    private static async Task<Created<EmpresaResposta>> CriarAsync(
        CriarEmpresaRequisicao requisicao,
        CriarEmpresaCasoDeUso casoDeUso,
        CancellationToken cancellationToken)
    {
        var resposta = await casoDeUso.ExecutarAsync(requisicao, cancellationToken);
        return TypedResults.Created($"/api/empresas/{resposta.Id}", resposta);
    }

    private static async Task<Ok<IReadOnlyList<EmpresaResposta>>> ListarAsync(
        IRepositorioEmpresas repositorio,
        CancellationToken cancellationToken)
    {
        var empresas = await repositorio.ListarAsync(cancellationToken);
        var resposta = empresas.Select(EmpresaResposta.DeEntidade).ToList();
        return TypedResults.Ok<IReadOnlyList<EmpresaResposta>>(resposta);
    }

    private static async Task<Results<Ok<EmpresaResposta>, NotFound>> ObterPorIdAsync(
        Guid id,
        IRepositorioEmpresas repositorio,
        CancellationToken cancellationToken)
    {
        var empresa = await repositorio.ObterPorIdAsync(id, cancellationToken);

        return empresa is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(EmpresaResposta.DeEntidade(empresa));
    }
}