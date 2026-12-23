using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using CentralInteligente.Aplicacao.Autenticacao;
using CentralInteligente.Aplicacao.Conhecimento;
using CentralInteligente.Aplicacao.Empresas;
using CentralInteligente.Aplicacao.IA;
using CentralInteligente.Dominio.Usuarios;

namespace CentralInteligente.API.Testes;

[Collection(ColecaoApiTestes.Nome)]
public sealed class ConhecimentoIaTestes(CentralInteligenteWebFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task AgenteIa_RagMultiTenant_NaoDeveVazarArtigosEntreEmpresas()
    {
        // Arrange: Empresa A cadastra um manual confidencial de reembolso
        var tokenA = await CriarEmpresaUsuarioELogarAsync(
            "Empresa IA Alfa Ltda", "IA Alfa", "12.345.678/0001-95",
            "admin.ia.alfa@teste.com", PerfilUsuario.Administrador);

        var clientA = CriarClienteAutenticado(tokenA);
        var respArtigo = await clientA.PostAsJsonAsync("/api/conhecimento", new CriarArtigoRequisicao(
            "Politica secreta de reembolso",
            "O reembolso de viagens da Alfa e aprovado em ate 48 horas pelo financeiro.",
            "Financeiro"));

        Assert.Equal(HttpStatusCode.Created, respArtigo.StatusCode);

        // Arrange: Empresa B (outro tenant, sem nenhum artigo cadastrado)
        var tokenB = await CriarEmpresaUsuarioELogarAsync(
            "Empresa IA Beta Ltda", "IA Beta", "98.765.432/0001-98",
            "admin.ia.beta@teste.com", PerfilUsuario.Administrador);

        var clientB = CriarClienteAutenticado(tokenB);

        // Act: Empresa A e Empresa B fazem a MESMA pergunta ao Agente de IA
        var respA = await clientA.PostAsJsonAsync("/api/ia/perguntar",
            new PerguntaAgenteRequisicao("Como funciona o reembolso de viagens?"));
        var respB = await clientB.PostAsJsonAsync("/api/ia/perguntar",
            new PerguntaAgenteRequisicao("Como funciona o reembolso de viagens?"));

        Assert.Equal(HttpStatusCode.OK, respA.StatusCode);
        Assert.Equal(HttpStatusCode.OK, respB.StatusCode);

        var agenteA = await respA.Content.ReadFromJsonAsync<RespostaAgente>();
        var agenteB = await respB.Content.ReadFromJsonAsync<RespostaAgente>();

        // Assert: Empresa A encontra e cita o artigo; Empresa B recebe ZERO fontes (isolamento total!)
        Assert.NotNull(agenteA);
        Assert.NotEmpty(agenteA.Fontes);
        Assert.Contains(agenteA.Fontes, f => f.Titulo == "Politica secreta de reembolso");
        Assert.Contains(agenteA.FerramentasUsadas, f => f.StartsWith("buscar_base_conhecimento"));

        Assert.NotNull(agenteB);
        Assert.Empty(agenteB.Fontes);
    }

    private HttpClient CriarClienteAutenticado(string token)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    private async Task<string> CriarEmpresaUsuarioELogarAsync(
        string razaoSocial, string nomeFantasia, string cnpj, string email, PerfilUsuario perfil)
    {
        var respEmpresa = await _client.PostAsJsonAsync("/api/empresas",
            new CriarEmpresaRequisicao(razaoSocial, nomeFantasia, cnpj));
        respEmpresa.EnsureSuccessStatusCode();
        var empresa = await respEmpresa.Content.ReadFromJsonAsync<EmpresaResposta>();

        var respRegistro = await _client.PostAsJsonAsync("/api/auth/registrar",
            new RegistrarUsuarioRequisicao(empresa!.Id, "Usuario IA", email, "SenhaForte@2026", perfil));
        respRegistro.EnsureSuccessStatusCode();

        var respLogin = await _client.PostAsJsonAsync("/api/auth/login",
            new LoginRequisicao(email, "SenhaForte@2026"));
        respLogin.EnsureSuccessStatusCode();
        var token = await respLogin.Content.ReadFromJsonAsync<TokenResposta>();

        return token!.AccessToken;
    }
}