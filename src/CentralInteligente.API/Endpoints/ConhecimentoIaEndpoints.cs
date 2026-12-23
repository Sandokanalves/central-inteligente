using CentralInteligente.Aplicacao.Conhecimento;
using CentralInteligente.Aplicacao.IA;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CentralInteligente.API.Endpoints;

public static class ConhecimentoIaEndpoints
{
    public static IEndpointRouteBuilder MapEndpointsConhecimentoIa(this IEndpointRouteBuilder app)
    {
        var grupoConhecimento = app.MapGroup("/api/conhecimento")
            .WithTags("Base de Conhecimento")
            .RequireAuthorization();

        grupoConhecimento.MapPost("/", CriarArtigoAsync)
            .RequireAuthorization(p => p.RequireRole("Administrador", "Atendente"))
            .WithName("CriarArtigoConhecimento");

        grupoConhecimento.MapGet("/", ListarArtigosAsync)
            .WithName("ListarArtigosConhecimento");

        var grupoIa = app.MapGroup("/api/ia")
            .WithTags("Agente de IA")
            .RequireAuthorization();

        grupoIa.MapPost("/perguntar", PerguntarAoAgenteAsync)
            .WithName("PerguntarAoAgente");

        return app;
    }

    private static async Task<Created<ArtigoResposta>> CriarArtigoAsync(
        CriarArtigoRequisicao requisicao,
        CriarArtigoCasoDeUso casoDeUso,
        CancellationToken cancellationToken)
    {
        var resposta = await casoDeUso.ExecutarAsync(requisicao, cancellationToken);
        return TypedResults.Created($"/api/conhecimento/{resposta.Id}", resposta);
    }

    private static async Task<Ok<IReadOnlyList<ArtigoResposta>>> ListarArtigosAsync(
        IRepositorioConhecimento repositorio,
        CancellationToken cancellationToken)
    {
        var artigos = await repositorio.ListarAsync(cancellationToken);
        var resposta = artigos.Select(ArtigoResposta.DeEntidade).ToList();
        return TypedResults.Ok<IReadOnlyList<ArtigoResposta>>(resposta);
    }

    private static async Task<Ok<RespostaAgente>> PerguntarAoAgenteAsync(
        PerguntaAgenteRequisicao requisicao,
        AgenteSuporteCasoDeUso agente,
        CancellationToken cancellationToken)
    {
        var resposta = await agente.ExecutarAsync(requisicao, cancellationToken);
        return TypedResults.Ok(resposta);
    }
}