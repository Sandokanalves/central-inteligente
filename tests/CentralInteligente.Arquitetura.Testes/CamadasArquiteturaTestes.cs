using NetArchTest.Rules;

namespace CentralInteligente.Arquitetura.Testes;

public class CamadasArquiteturaTestes
{
  private const string NamespaceAplicacao = "CentralInteligente.Aplicacao";
  private const string NamespaceInfraestrutura = "CentralInteligente.Infraestrutura";
  private const string NamespaceApi = "CentralInteligente.API";

[Fact]
public void Dominio_NaoDeveDepender_DeCamadasExternas()
{
    //Arrange
    var assemblyDominio = Dominio.ReferenciaDeAssembly.Assembly;
    string[] camadasProibidas = 
    [
        NamespaceAplicacao,
        NamespaceInfraestrutura,
        NamespaceApi
    ];

    //Act ( Agir)
    var resultado = Types
    .InAssembly(assemblyDominio)
    .ShouldNot()
    .HaveDependencyOnAny(camadasProibidas)
    .GetResult();

    //Assert(Verificar)
    Assert.True(resultado.IsSuccessful, $"Tipos que violam a regra: {string.Join(", ", resultado.FailingTypes?.Select(t => t.FullName) ?? [])}");
}


[Fact]
public void Aplicacao_NaoDeveDepender_DeInfraestruturaOuApi()
{
    //Arrange
    var assemblyAplicacao = Aplicacao.ReferenciaDeAssembly.Assembly;
    string[] camadasProibidas =
    [
        NamespaceInfraestrutura,
        NamespaceApi,
    ];

    //Act 
    var resultado = Types
    .InAssembly(assemblyAplicacao)
    .ShouldNot()
    .HaveDependencyOnAny(camadasProibidas)
    .GetResult();

    //Assert
    Assert.True(resultado.IsSuccessful, $"Tipos que violam a regra: {string.Join(", ", resultado.FailingTypes?.Select(t => t.FullName) ?? [])}");
       
}

}