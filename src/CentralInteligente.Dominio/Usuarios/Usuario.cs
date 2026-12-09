using CentralInteligente.Dominio.Comum;

namespace CentralInteligente.Dominio.Usuarios;

public sealed class Usuario : EntidadeMultiTenant
{
    public string Nome { get; private set; }
    public Email Email { get; private set; }
    public string SenhaHash { get; private set; }
    public PerfilUsuario Perfil { get; private set; }
    public bool Ativo { get; private set; }

    private Usuario(
        Guid empresaId,
        string nome,
        Email email,
        string senhaHash,
        PerfilUsuario perfil) : base(empresaId)
    {
        Nome = nome;
        Email = email;
        SenhaHash = senhaHash;
        Perfil = perfil;
        Ativo = true;
    }

    // Construtor reservado para o EF Core
    private Usuario()
    {
        Nome = null!;
        Email = null!;
        SenhaHash = null!;
    }

    public static Usuario Criar(
        Guid empresaId,
        string nome,
        Email email,
        string senhaHash,
        PerfilUsuario perfil)
    {
        if (string.IsNullOrWhiteSpace(nome) || nome.Trim().Length < 2)
            throw new ExcecaoDeDominio("O nome do usuário é obrigatório.");

        if (email is null)
            throw new ExcecaoDeDominio("O e-mail é obrigatório.");

        if (string.IsNullOrWhiteSpace(senhaHash))
            throw new ExcecaoDeDominio("O hash da senha é obrigatório.");

        if (!Enum.IsDefined(perfil))
            throw new ExcecaoDeDominio("Perfil de usuário inválido.");

        return new Usuario(empresaId, nome.Trim(), email, senhaHash, perfil);
    }

    public void Desativar()
    {
        if (!Ativo) return;
        Ativo = false;
        RegistrarAtualizacao();
    }

    public void Reativar()
    {
        if (Ativo) return;
        Ativo = true;
        RegistrarAtualizacao();
    }
}