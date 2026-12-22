using CentralInteligente.Infraestrutura.Persistencia;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using RabbitMQ.Client;

namespace CentralInteligente.API.Saude;

public sealed class PostgresHealthCheck(CentralInteligenteDbContext contexto) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await contexto.Database.CanConnectAsync(cancellationToken)
                ? HealthCheckResult.Healthy("PostgreSQL respondendo.")
                : HealthCheckResult.Unhealthy("PostgreSQL indisponível.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("PostgreSQL indisponível.", ex);
        }
    }
}

public sealed class RedisHealthCheck(IDistributedCache cache) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await cache.GetStringAsync("saude:ping", cancellationToken);
            return HealthCheckResult.Healthy("Redis respondendo.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Redis indisponível.", ex);
        }
    }
}

public sealed class RabbitMqHealthCheck(IConfiguration configuracao) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var uri = configuracao.GetConnectionString("RabbitMq")
                ?? throw new InvalidOperationException("Connection string 'RabbitMq' não configurada.");

            var factory = new ConnectionFactory { Uri = new Uri(uri) };
            await using var conexao = await factory.CreateConnectionAsync(cancellationToken);

            return conexao.IsOpen
                ? HealthCheckResult.Healthy("RabbitMQ respondendo.")
                : HealthCheckResult.Unhealthy("RabbitMQ indisponível.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("RabbitMQ indisponível.", ex);
        }
    }
}