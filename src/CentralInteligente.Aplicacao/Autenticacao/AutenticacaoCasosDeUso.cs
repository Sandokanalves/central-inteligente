using CentralInteligente.Aplicacao.Comum;
using CentralInteligente.Aplicacao.Empresas;
using CentralInteligente.Dominio.Comum;
using CentralInteligente.Dominio.Usuarios;

namespace CentralInteligente.Aplicacao.Autenticacao;

public sealed class RegistrarUsuarioCasoDeUso(
    IRepositorioEmpresas repositorioEmpresas,
    IRepositorioUsuarios repositorioUsuarios,
    IServicoHashSenha servicoHashSenha,
    IUnidadeDeTrabalho unidadeDeTrabalho)
{
    public async Task<Guid> ExecutarAsync(
        RegistrarUsuarioRequisicao requisicao,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(requisicao.Senha) || requisicao.Senha.Length < 8)
            throw new ExcecaoDeDominio("A senha deve ter pelo menos 8 caracteres.");

        var empresa = await repositorioEmpresas.ObterPorIdAsync(requisicao.EmpresaId, cancellationToken);
        if (empresa is null || !empresa.PodeAbrirChamados())
            throw new ExcecaoDeDominio("Empresa não encontrada ou inativa.");

        var email = Email.Criar(requisicao.Email);
        if (await repositorioUsuarios.ExistePorEmailAsync(email, cancellationToken))
            throw new ExcecaoDeDominio("Já existe um usuário cadastrado com este e-mail.");

        var senhaHash = servicoHashSenha.GerarHash(requisicao.Senha);

        var usuario = Usuario.Criar(
            requisicao.EmpresaId,
            requisicao.Nome,
            email,
            senhaHash,
            requisicao.Perfil);

        await repositorioUsuarios.AdicionarAsync(usuario, cancellationToken);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return usuario.Id;
    }
}

public sealed class LoginCasoDeUso(
    IRepositorioUsuarios repositorioUsuarios,
    IServicoHashSenha servicoHashSenha,
    IGeradorTokenJwt geradorToken)
{
    public async Task<TokenResposta> ExecutarAsync(
        LoginRequisicao requisicao,
        CancellationToken cancellationToken = default)
    {
        var email = Email.Criar(requisicao.Email);
        var usuario = await repositorioUsuarios.ObterPorEmailParaLoginAsync(email, cancellationToken);

        if (usuario is null || !usuario.Ativo || !servicoHashSenha.Verificar(requisicao.Senha, usuario.SenhaHash))
            throw new ExcecaoDeDominio("E-mail ou senha inválidos.");

        return geradorToken.Gerar(usuario);
    }
}