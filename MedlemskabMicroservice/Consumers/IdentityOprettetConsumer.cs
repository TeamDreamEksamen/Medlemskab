using System.Text;
using System.Text.Json;
using MedlemskabMicroservice.MedlemskabRepositories;
using RabbitMQ.AMQP.Client;

namespace MedlemskabMicroservice.MedlemskabMessaging;

public class IdentityOprettetConsumer : BackgroundService
{
    private readonly IConnection _connection;
   

    public IdentityOprettetConsumer(IConnection connection)
    {
        _connection = connection;
    }
    
    
    protected async override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        IConsumer consumer = await _connection.ConsumerBuilder()
            .Queue("IdentityQueue")
            .MessageHandler((ctx, msg) =>
            {
                string json = Encoding.UTF8.GetString(msg.Body());
                Console.WriteLine($"Besked modtaget: {json}");
                {
                    var evt = JsonSerializer.Deserialize<OpretEvent>(json);
                    Console.WriteLine(
                        $"Identitet: {evt.Id} og MedlemsId: {evt.MedlemsId} er oprettet for {evt.FullName}");
                }
                ctx.Accept();
                return Task.CompletedTask;
                
            }).BuildAndStartAsync();
    }
    public record OpretEvent(Guid Id, Guid MedlemsId, string FullName);
}