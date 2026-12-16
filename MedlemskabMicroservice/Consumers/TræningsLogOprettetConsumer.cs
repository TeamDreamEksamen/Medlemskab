using System.Text;
using System.Text.Json;
using RabbitMQ.AMQP.Client;

namespace MedlemskabMicroservice.MedlemskabMessaging;

public class TræningsLogOprettetConsumer : BackgroundService
{
    private readonly IConnection _connection;

    public TræningsLogOprettetConsumer(IConnection connection)
    {
        _connection = connection;
    }


    protected async override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        IConsumer consumer = await _connection.ConsumerBuilder()
            .Queue("ProgressionQueue")
            .MessageHandler((ctx, message) =>
            {
                string json = Encoding.UTF8.GetString(message.Body());
                Console.WriteLine($"Besked modtaget: {json}");
                {
                    var evt = JsonSerializer.Deserialize<OpretEvent>(json);
                    Console.WriteLine($"Log: {evt.LogId} er oprettet for medlem: {evt.MedlemsId}. Dato: {evt.Tidspunkt}");
                }
                ctx.Accept();
                return Task.CompletedTask;
                
            })
            .BuildAndStartAsync();
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    public record OpretEvent(Guid LogId, Guid MedlemsId, DateTime Tidspunkt);
}

