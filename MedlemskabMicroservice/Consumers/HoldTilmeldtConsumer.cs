using System.Text;
using System.Text.Json;
using RabbitMQ.AMQP.Client;

namespace MedlemskabMicroservice.MedlemskabMessaging;

public class HoldTilmeldtConsumer : BackgroundService
{
    private readonly IConnection _connection;

    public HoldTilmeldtConsumer(IConnection connection)
    {
        _connection = connection;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        IConsumer consumer = await _connection.ConsumerBuilder()
            .Queue("HoldQueue")
            .MessageHandler((ctx, message) =>
            {
                string json = Encoding.UTF8.GetString(message.Body()!);
                Console.WriteLine($"Received a message: {json}");
                
                {
                    var evt = JsonSerializer.Deserialize<HoldEvent>(json);
                    Console.WriteLine($"Type = '{evt?.Type}'");

                    if (evt?.Type == "HoldTilmeldt")
                        Console.WriteLine($"Medlem {evt.MedlemId} er tilmeldt hold {evt.HoldId}");
                    else if (evt?.Type == "SatPaaVenteliste")
                        Console.WriteLine($"Medlem {evt.MedlemId} er sat på venteliste til hold {evt.HoldId}");
                    else if (evt?.Type == "Afmeldt")
                        Console.WriteLine($"Medlem {evt.MedlemId} er afmeldt hold {evt.HoldId}");
                    else
                        Console.WriteLine("Ukendt Type");
                }

                ctx.Accept();
                return Task.CompletedTask;
            })
            .BuildAndStartAsync();

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}

public record HoldEvent(Guid MedlemId, Guid HoldId, string HoldNavn, string Type);