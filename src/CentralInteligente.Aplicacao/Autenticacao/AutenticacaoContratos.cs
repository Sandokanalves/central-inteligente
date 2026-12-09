using CentralInteligente.Dominio.Usuarios;

namespace CentralInteligente.Aplicacao.Autenticacao;

public interface IServicoHashSenha
{
    string GerarHash(string senha);
    bool Verificar(string senha, string hashArmazenado);
}

public interface IGeradorTokenJwt
{
    TokenResposta Gerar(Usuario usuario);
}

public interface IRepositorioUsuarios
{
    Task AdicionarAsync(Usuario usuario, CancellationToken cancellationToken = default);
    Task<bool> ExistePorEmailAsync(Email email, CancellationToken cancellationToken = default);
    Task<Usuario?> ObterPorEmailParaLoginAsync(Email email, CancellationToken cancellationToken = default);
}

public sealed record RegistrarUsuarioRequisicao(
    Guid EmpresaId,
    string Nome,
    string Email,
    string Senha,
    PerfilUsuario Perfil);

public sealed record LoginRequisicao(
    string Email,
    string Senha);

public sealed record TokenResposta(
    string AccessToken,
    DateTimeOffset ExpiraEmUtc);