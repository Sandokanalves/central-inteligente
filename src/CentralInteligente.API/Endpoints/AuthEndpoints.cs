using System.Security.Claims;
using CentralInteligente.Aplicacao.Autenticacao;
using CentralInteligente.Aplicacao.Comum;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CentralInteligente.API.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapEndpointsAuth(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/auth")
            .WithTags("Autenticacao");

        grupo.MapPost("/registrar", RegistrarAsync)
            .WithName("RegistrarUsuario");

        grupo.MapPost("/login", LoginAsync)
            .WithName("Login");

        grupo.MapGet("/eu", ObterUsuarioAtual)
            .RequireAuthorization()
            .WithName("ObterUsuarioAtual");

        return app;
    }

    private static async Task<Created<object>> RegistrarAsync(
        RegistrarUsuarioRequisicao requisicao,
        RegistrarUsuarioCasoDeUso casoDeUso,
        CancellationToken cancellationToken)
    {
        var id = await casoDeUso.ExecutarAsync(requisicao, cancellationToken);
        return TypedResults.Created($"/api/usuarios/{id}", (object)new { id });
    }

    private static async Task<Ok<TokenResposta>> LoginAsync(
        LoginRequisicao requisicao,
        LoginCasoDeUso casoDeUso,
        CancellationToken cancellationToken)
    {
        var token = await casoDeUso.ExecutarAsync(requisicao, cancellationToken);
        return TypedResults.Ok(token);
    }

    private static Ok<object> ObterUsuarioAtual(
        ClaimsPrincipal usuario,
        IContextoTenant contextoTenant)
    {
        return TypedResults.Ok((object)new
        {
            usuarioId = usuario.FindFirstValue(ClaimTypes.NameIdentifier),
            email = usuario.FindFirstValue(ClaimTypes.Email),
            perfil = usuario.FindFirstValue(ClaimTypes.Role),
            empresaId = contextoTenant.EmpresaId
        });
    }
}