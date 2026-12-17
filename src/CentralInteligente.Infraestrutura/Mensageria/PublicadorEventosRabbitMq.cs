using System.Text;
using System.Text.Json;
using CentralInteligente.Aplicacao.Comum;
using RabbitMQ.Client;

namespace CentralInteligente.Infraestrutura.Mensageria;

public sealed class PublicadorEventosRabbitMq(string rabbitMqConnectionString) : IPublicadorEventos
{
    public const string NomeExchange = "central.eventos";
    private static readonly JsonSerializerOptions OpcoesJson = new(JsonSerializerDefaults.Web);

    public async Task PublicarAsync<T>(
        string routingKey,
        T evento,
        CancellationToken cancellationToken = default)
    {
        var factory = new ConnectionFactory { Uri = new Uri(rabbitMqConnectionString) };

        await using var conexao = await factory.CreateConnectionAsync(cancellationToken);
        await using var canal = await conexao.CreateChannelAsync(cancellationToken: cancellationToken);

        await canal.ExchangeDeclareAsync(
            exchange: NomeExchange,
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false,
            cancellationToken: cancellationToken);

        var corpo = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(evento, OpcoesJson));
        var propriedades = new BasicProperties
        {
            Persistent = true,
            ContentType = "application/json"
        };

        await canal.BasicPublishAsync(
            exchange: NomeExchange,
            routingKey: routingKey,
            mandatory: false,
            basicProperties: propriedades,
            body: corpo,
            cancellationToken: cancellationToken);
    }
}