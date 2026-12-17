using System.Text;
using System.Text.Json;
using CentralInteligente.Aplicacao.Chamados;
using CentralInteligente.Infraestrutura.Mensageria;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace CentralInteligente.API.Workers;

public sealed class ConsumidorNotificacoesChamado(
    IConfiguration configuracao,
    ILogger<ConsumidorNotificacoesChamado> logger) : BackgroundService
{
    private const string NomeFila = "notificacoes.chamado-aberto";
    private const string RoutingKey = "chamado.aberto";
    private static readonly JsonSerializerOptions OpcoesJson = new(JsonSerializerDefaults.Web);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var uri = configuracao.GetConnectionString("RabbitMq")
            ?? throw new InvalidOperationException("Connection string 'RabbitMq' não configurada.");

        var factory = new ConnectionFactory { Uri = new Uri(uri) };

        await using var conexao = await factory.CreateConnectionAsync(stoppingToken);
        await using var canal = await conexao.CreateChannelAsync(cancellationToken: stoppingToken);

        await canal.ExchangeDeclareAsync(
            PublicadorEventosRabbitMq.NomeExchange,
            ExchangeType.Topic,
            durable: true,
            autoDelete: false,
            cancellationToken: stoppingToken);

        await canal.QueueDeclareAsync(
            queue: NomeFila,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: stoppingToken);

        await canal.QueueBindAsync(
            queue: NomeFila,
            exchange: PublicadorEventosRabbitMq.NomeExchange,
            routingKey: RoutingKey,
            cancellationToken: stoppingToken);

        var consumidor = new AsyncEventingBasicConsumer(canal);
        consumidor.ReceivedAsync += async (_, ea) =>
        {
            try
            {
                var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                var evento = JsonSerializer.Deserialize<ChamadoAbertoEvento>(json, OpcoesJson);

                logger.LogInformation(
                    "[WORKER NOTIFICACAO] Novo chamado {Protocolo} (Empresa {EmpresaId}) | Prioridade: {Prioridade} | SLA até: {Prazo}",
                    evento?.Protocolo,
                    evento?.EmpresaId,
                    evento?.Prioridade,
                    evento?.PrazoResolucaoUtc);

                // ACK manual: só confirma ao RabbitMQ após processar com sucesso!
                await canal.BasicAckAsync(ea.DeliveryTag, multiple: false, cancellationToken: stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro ao processar mensagem {DeliveryTag}", ea.DeliveryTag);
                await canal.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: false, cancellationToken: stoppingToken);
            }
        };

        await canal.BasicConsumeAsync(
            queue: NomeFila,
            autoAck: false,
            consumer: consumidor,
            cancellationToken: stoppingToken);

        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            // Encerramento limpo quando a API para
        }
    }
}