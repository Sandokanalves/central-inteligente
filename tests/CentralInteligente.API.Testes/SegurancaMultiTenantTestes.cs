using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using CentralInteligente.Aplicacao.Autenticacao;
using CentralInteligente.Aplicacao.Chamados;
using CentralInteligente.Aplicacao.Empresas;
using CentralInteligente.Dominio.Chamados;
using CentralInteligente.Dominio.Usuarios;

namespace CentralInteligente.API.Testes;

public sealed class SegurancaMultiTenantTestes(CentralInteligenteWebFactory factory)
    : IClassFixture<CentralInteligenteWebFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task RotasProtegidas_SemToken_DevemRetornar401Unauthorized()
    {
        var resposta = await _client.GetAsync("/api/chamados");

        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
    }

    [Fact]
    public async Task IsolamentoMultiTenant_EmpresaBNaoPodeVerNemAcessarChamadoDaEmpresaA()
    {
        // Arrange: cria Empresa A + Admin A + abre chamado na Empresa A
        var tokenA = await CriarEmpresaUsuarioELogarAsync(
            "Empresa A Ltda", "Empresa A", "11.222.333/0001-81",
            "admin.a@teste.com", PerfilUsuario.Administrador);

        var clientA = CriarClienteAutenticado(tokenA);
        var respChamadoA = await clientA.PostAsJsonAsync("/api/chamados", new AbrirChamadoRequisicao(
            "Falha no servidor de notas", "Timeout constante.", PrioridadeChamado.Critica));

        Assert.Equal(HttpStatusCode.Created, respChamadoA.StatusCode);
        var chamadoA = await respChamadoA.Content.ReadFromJsonAsync<ChamadoResposta>();
        Assert.NotNull(chamadoA);

        // Arrange: cria Empresa B + Admin B
        var tokenB = await CriarEmpresaUsuarioELogarAsync(
            "Empresa B Ltda", "Empresa B", "04.252.011/0001-10",
            "admin.b@teste.com", PerfilUsuario.Administrador);

        var clientB = CriarClienteAutenticado(tokenB);

        // Act: Empresa B tenta listar e tenta acessar direto pelo ID da Empresa A (IDOR)
        var listaB = await clientB.GetFromJsonAsync<List<ChamadoResposta>>("/api/chamados");
        var tentativaIdor = await clientB.GetAsync($"/api/chamados/{chamadoA.Id}");

        // Assert
        Assert.NotNull(listaB);
        Assert.Empty(listaB);
        Assert.Equal(HttpStatusCode.NotFound, tentativaIdor.StatusCode);
    }

    [Fact]
    public async Task Rbac_ClienteNaoPodeIniciarAtendimento_DeveRetornar403Forbidden()
    {
        var tokenCliente = await CriarEmpresaUsuarioELogarAsync(
            "Empresa C Ltda", "Empresa C", "45.997.418/0001-53",
            "cliente.c@teste.com", PerfilUsuario.Cliente);

        var client = CriarClienteAutenticado(tokenCliente);

        var respChamado = await client.PostAsJsonAsync("/api/chamados", new AbrirChamadoRequisicao(
            "Duvida de acesso", "Nao consigo trocar senha.", PrioridadeChamado.Baixa));
        var chamado = await respChamado.Content.ReadFromJsonAsync<ChamadoResposta>();
        Assert.NotNull(chamado);

        var respIniciar = await client.PostAsync($"/api/chamados/{chamado.Id}/iniciar", null);

        Assert.Equal(HttpStatusCode.Forbidden, respIniciar.StatusCode);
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
            new RegistrarUsuarioRequisicao(empresa!.Id, "Usuario Teste", email, "SenhaForte@2026", perfil));
        respRegistro.EnsureSuccessStatusCode();

        var respLogin = await _client.PostAsJsonAsync("/api/auth/login",
            new LoginRequisicao(email, "SenhaForte@2026"));
        respLogin.EnsureSuccessStatusCode();
        var token = await respLogin.Content.ReadFromJsonAsync<TokenResposta>();

        return token!.AccessToken;
    }
}