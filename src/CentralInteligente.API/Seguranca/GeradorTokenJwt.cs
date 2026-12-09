using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CentralInteligente.Aplicacao.Autenticacao;
using CentralInteligente.Dominio.Usuarios;
using Microsoft.IdentityModel.Tokens;

namespace CentralInteligente.API.Seguranca;

public sealed class GeradorTokenJwt(IConfiguration configuracao) : IGeradorTokenJwt
{
    public TokenResposta Gerar(Usuario usuario)
    {
        var chaveSecreta = configuracao["Jwt:ChaveSecreta"]
            ?? throw new InvalidOperationException("Jwt:ChaveSecreta não configurada.");
        var emissor = configuracao["Jwt:Emissor"] ?? "CentralInteligente";
        var audiencia = configuracao["Jwt:Audiencia"] ?? "CentralInteligente.Clientes";

        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chaveSecreta));
        var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);

        var expiraEmUtc = DateTimeOffset.UtcNow.AddHours(1);

        Claim[] claims =
        [
            new(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, usuario.Email.Endereco),
            new(ClaimTypes.Role, usuario.Perfil.ToString()),
            new("empresa_id", usuario.EmpresaId.ToString())
        ];

        var token = new JwtSecurityToken(
            issuer: emissor,
            audience: audiencia,
            claims: claims,
            expires: expiraEmUtc.UtcDateTime,
            signingCredentials: credenciais);

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        return new TokenResposta(tokenString, expiraEmUtc);
    }
}