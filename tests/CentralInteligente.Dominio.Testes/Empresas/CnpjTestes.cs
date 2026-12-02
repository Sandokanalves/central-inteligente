using CentralInteligente.Dominio.Comum;
using CentralInteligente.Dominio.Empresas;

namespace CentralInteligente.Dominio.Testes.Empresas;

public class CnpjTestes
{
    [Fact]
    public void Criar_ComCnpjValidoFormatado_DeveLimparEDevolverValido()
    {
        // Arrange & Act
        var cnpj = Cnpj.Criar("11.222.333/0001-81");

        // Assert
        Assert.Equal("11222333000181", cnpj.Numero);
        Assert.Equal("11.222.333/0001-81", cnpj.Formatado());
    }

    [Fact]
    public void Igualdade_DoisCnpjsComMesmoNumero_DevemSerIguais()
    {
        var cnpj1 = Cnpj.Criar("11.222.333/0001-81");
        var cnpj2 = Cnpj.Criar("11222333000181");

        Assert.Equal(cnpj1, cnpj2);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("1234567890123")]
    [InlineData("11111111111111")]
    [InlineData("11.222.333/0001-99")]
    public void Criar_ComCnpjInvalido_DeveLancarExcecaoDeDominio(string valorInvalido)
    {
        Assert.Throws<ExcecaoDeDominio>(() => Cnpj.Criar(valorInvalido));
    }
}