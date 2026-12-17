namespace CentralInteligente.Aplicacao.Comum;

public interface IPublicadorEventos
{
    Task PublicarAsync<T>(string routingKey, T evento, CancellationToken cancellationToken = default);
}