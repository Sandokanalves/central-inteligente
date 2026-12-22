using System.Net;
using CentralInteligente.API.Middlewares;

namespace CentralInteligente.API.Testes;

[Collection(ColecaoApiTestes.Nome)] 
public sealed class ObservabilidadeTestes(CentralInteligenteWebFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task HealthLive_DeveRetornar200HealthyComCorrelationId()
    {
        var resposta = await _client.GetAsync("/health/live");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.True(resposta.Headers.Contains(CorrelationIdMiddleware.NomeHeader));
    }

    [Fact]
    public async Task HealthReady_ComInfraestruturaSaudavel_DeveRetornar200Healthy()
    {
        var resposta = await _client.GetAsync("/health/ready");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
    }
}