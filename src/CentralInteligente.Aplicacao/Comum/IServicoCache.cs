namespace CentralInteligente.Aplicacao.Comum;

public interface IServicoCache
{
    Task<T?> ObterAsync<T>(string chave, CancellationToken cancellationToken = default);
    Task DefinirAsync<T>(string chave, T valor, TimeSpan expiracao, CancellationToken cancellationToken = default);
    Task RemoverAsync(string chave, CancellationToken cancellationToken = default);
}