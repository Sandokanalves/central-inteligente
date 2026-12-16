using System.Text.Json;
using CentralInteligente.Aplicacao.Comum;
using Microsoft.Extensions.Caching.Distributed;

namespace CentralInteligente.Infraestrutura.Cache;

public sealed class ServicoCacheRedis(IDistributedCache cache) : IServicoCache
{
    private static readonly JsonSerializerOptions OpcoesJson = new(JsonSerializerDefaults.Web);

    public async Task<T?> ObterAsync<T>(string chave, CancellationToken cancellationToken = default)
    {
        var json = await cache.GetStringAsync(chave, cancellationToken);
        return json is null ? default : JsonSerializer.Deserialize<T>(json, OpcoesJson);
    }

    public async Task DefinirAsync<T>(
        string chave,
        T valor,
        TimeSpan expiracao,
        CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(valor, OpcoesJson);
        var opcoes = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiracao
        };

        await cache.SetStringAsync(chave, json, opcoes, cancellationToken);
    }

    public Task RemoverAsync(string chave, CancellationToken cancellationToken = default) =>
        cache.RemoveAsync(chave, cancellationToken);
}