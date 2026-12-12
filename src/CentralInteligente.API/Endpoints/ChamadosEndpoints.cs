using System.Security.Claims;
using CentralInteligente.Aplicacao.Chamados;
using CentralInteligente.Dominio.Chamados;
using CentralInteligente.Dominio.Comum;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CentralInteligente.API.Endpoints;

public static class ChamadosEndpoints
{
    public static IEndpointRouteBuilder MapEndpointsChamados(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/chamados")
            .WithTags("Chamados")
            .RequireAuthorization();

        grupo.MapPost("/", AbrirAsync)
            .WithName("AbrirChamado");

        grupo.MapGet("/", ListarAsync)
            .WithName("ListarChamados");

        grupo.MapGet("/{id:guid}", ObterPorIdAsync)
            .WithName("ObterChamadoPorId");

        grupo.MapPost("/{id:guid}/iniciar", IniciarAtendimentoAsync)
            .RequireAuthorization(p => p.RequireRole("Administrador", "Atendente"))
            .WithName("IniciarAtendimentoChamado");

        grupo.MapPost("/{id:guid}/resolver", ResolverAsync)
            .RequireAuthorization(p => p.RequireRole("Administrador", "Atendente"))
            .WithName("ResolverChamado");

        grupo.MapPost("/{id:guid}/reabrir", ReabrirAsync)
            .WithName("ReabrirChamado");

        grupo.MapPost("/{id:guid}/cancelar", CancelarAsync)
            .WithName("CancelarChamado");

        return app;
    }

    private static async Task<Created<ChamadoResposta>> AbrirAsync(
        AbrirChamadoRequisicao requisicao,
        AbrirChamadoCasoDeUso casoDeUso,
        CancellationToken cancellationToken)
    {
        var resposta = await casoDeUso.ExecutarAsync(requisicao, cancellationToken);
        return TypedResults.Created($"/api/chamados/{resposta.Id}", resposta);
    }

    private static async Task<Ok<IReadOnlyList<ChamadoResposta>>> ListarAsync(
        StatusChamado? status,
        IRepositorioChamados repositorio,
        CancellationToken cancellationToken)
    {
        var chamados = await repositorio.ListarAsync(status, cancellationToken);
        var resposta = chamados.Select(ChamadoResposta.DeEntidade).ToList();
        return TypedResults.Ok<IReadOnlyList<ChamadoResposta>>(resposta);
    }

    private static async Task<Results<Ok<ChamadoResposta>, NotFound>> ObterPorIdAsync(
        Guid id,
        IRepositorioChamados repositorio,
        CancellationToken cancellationToken)
    {
        var chamado = await repositorio.ObterPorIdAsync(id, cancellationToken);
        return chamado is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(ChamadoResposta.DeEntidade(chamado));
    }

    private static async Task<Ok<ChamadoResposta>> IniciarAtendimentoAsync(
        Guid id,
        ClaimsPrincipal usuario,
        AlterarStatusChamadoCasoDeUso casoDeUso,
        CancellationToken cancellationToken)
    {
        var valorId = usuario.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(valorId, out var responsavelId))
            throw new ExcecaoDeDominio("Usuário não identificado no token.");

        var resposta = await casoDeUso.IniciarAtendimentoAsync(id, responsavelId, cancellationToken);
        return TypedResults.Ok(resposta);
    }

    private static async Task<Ok<ChamadoResposta>> ResolverAsync(
        Guid id,
        AlterarStatusChamadoCasoDeUso casoDeUso,
        CancellationToken cancellationToken)
    {
        var resposta = await casoDeUso.ResolverAsync(id, cancellationToken);
        return TypedResults.Ok(resposta);
    }

    private static async Task<Ok<ChamadoResposta>> ReabrirAsync(
        Guid id,
        AlterarStatusChamadoCasoDeUso casoDeUso,
        CancellationToken cancellationToken)
    {
        var resposta = await casoDeUso.ReabrirAsync(id, cancellationToken);
        return TypedResults.Ok(resposta);
    }

    private static async Task<Ok<ChamadoResposta>> CancelarAsync(
        Guid id,
        AlterarStatusChamadoCasoDeUso casoDeUso,
        CancellationToken cancellationToken)
    {
        var resposta = await casoDeUso.CancelarAsync(id, cancellationToken);
        return TypedResults.Ok(resposta);
    }
}