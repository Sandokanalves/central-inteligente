using CentralInteligente.Infraestrutura.Persistencia;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CentralInteligente.API.Testes;

public sealed class CentralInteligenteWebFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string ConnectionStringTestes =
        "Host=localhost;Port=5432;Database=central_inteligente_testes;Username=postgres;Password=dev_local_password";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // UseSetting roda ANTES do Program.cs ler builder.Configuration
        builder.UseSetting("ConnectionStrings:Padrao", ConnectionStringTestes);
        builder.UseSetting("Jwt:ChaveSecreta", "ChaveSecretaTestesIntegracaoCentralInteligente2026!");
        builder.UseSetting("Jwt:Emissor", "CentralInteligente");
        builder.UseSetting("Jwt:Audiencia", "CentralInteligente.Clientes");
        builder.UseSetting("ConnectionStrings:Redis", "localhost:6379");
        builder.UseSetting("ConnectionStrings:RabbitMq", "amqp://guest:dev_local_password@localhost:5672");
        builder.UseSetting("IA:Provedor", "Local");
    }

    public async Task InitializeAsync()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CentralInteligenteDbContext>();

        // Recria o banco exclusivo de testes limpo com todas as migrations
        await db.Database.EnsureDeletedAsync();
        await db.Database.MigrateAsync();
    }

    public new Task DisposeAsync() => base.DisposeAsync().AsTask();
}
[CollectionDefinition(Nome)]
public sealed class ColecaoApiTestes : ICollectionFixture<CentralInteligenteWebFactory>
{
    public const string Nome = "API Testes";
}