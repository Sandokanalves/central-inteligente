using CentralInteligente.Dominio.Comum;
using CentralInteligente.Dominio.Empresas;

namespace CentralInteligente.Dominio.Testes.Empresas;

public class EmpresaTestes
{
    private static Cnpj CriarCnpjValido() => Cnpj.Criar("11.222.333/0001-81");

    [Fact]
    public void Criar_ComDadosValidos_DeveNascerAtivaEPermitirChamados()
    {
        var empresa = Empresa.Criar("  Tech Ltda  ", "  Tech  ", CriarCnpjValido());

        Assert.NotEqual(Guid.Empty, empresa.Id);
        Assert.Equal("Tech Ltda", empresa.RazaoSocial);
        Assert.Equal("Tech", empresa.NomeFantasia);
        Assert.Equal(StatusEmpresa.Ativa, empresa.Status);
        Assert.True(empresa.PodeAbrirChamados());
        Assert.Null(empresa.AtualizadoEmUtc);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Criar_ComRazaoSocialInvalida_DeveLancarExcecaoDeDominio(string razaoSocial)
    {
        Assert.Throws<ExcecaoDeDominio>(() =>
            Empresa.Criar(razaoSocial, "Tech", CriarCnpjValido()));
    }

    [Fact]
    public void Suspender_EmpresaAtiva_DeveAlterarStatusENaoPermitirChamados()
    {
        var empresa = Empresa.Criar("Tech Ltda", "Tech", CriarCnpjValido());

        empresa.Suspender();

        Assert.Equal(StatusEmpresa.Suspensa, empresa.Status);
        Assert.False(empresa.PodeAbrirChamados());
        Assert.NotNull(empresa.AtualizadoEmUtc);
    }

    [Fact]
    public void Suspender_EmpresaInativa_DeveLancarExcecaoDeDominio()
    {
        var empresa = Empresa.Criar("Tech Ltda", "Tech", CriarCnpjValido());
        empresa.Desativar();

        Assert.Throws<ExcecaoDeDominio>(() => empresa.Suspender());
    }

    [Fact]
    public void Reativar_EmpresaSuspensa_DeveVoltarParaAtiva()
    {
        var empresa = Empresa.Criar("Tech Ltda", "Tech", CriarCnpjValido());
        empresa.Suspender();

        empresa.Reativar();

        Assert.Equal(StatusEmpresa.Ativa, empresa.Status);
        Assert.True(empresa.PodeAbrirChamados());
    }
}