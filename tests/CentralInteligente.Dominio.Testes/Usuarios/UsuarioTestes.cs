using CentralInteligente.Dominio.Comum;
using CentralInteligente.Dominio.Usuarios;

namespace CentralInteligente.Dominio.Testes.Usuarios;

public class UsuarioTestes
{
    [Fact]
    public void Email_CriarValido_DeveNormalizarParaMinusculo()
    {
        var email = Email.Criar("  Admin@Empresa.COM  ");

        Assert.Equal("admin@empresa.com", email.Endereco);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("email-sem-arroba")]
    [InlineData("@sem-usuario.com")]
    public void Email_CriarInvalido_DeveLancarExcecaoDeDominio(string valorInvalido)
    {
        Assert.Throws<ExcecaoDeDominio>(() => Email.Criar(valorInvalido));
    }

    [Fact]
    public void Usuario_CriarValido_DeveNascerAtivoEVinculadoAEmpresa()
    {
        var empresaId = Guid.CreateVersion7();
        var usuario = Usuario.Criar(
            empresaId,
            "Ana Silva",
            Email.Criar("ana@empresa.com"),
            "hash-seguro-simulado",
            PerfilUsuario.Administrador);

        Assert.Equal(empresaId, usuario.EmpresaId);
        Assert.True(usuario.Ativo);
        Assert.Equal(PerfilUsuario.Administrador, usuario.Perfil);
    }

    [Fact]
    public void Usuario_SemEmpresaId_DeveLancarExcecaoDeDominio()
    {
        Assert.Throws<ExcecaoDeDominio>(() =>
            Usuario.Criar(Guid.Empty, "Ana", Email.Criar("ana@empresa.com"), "hash", PerfilUsuario.Atendente));
    }
}