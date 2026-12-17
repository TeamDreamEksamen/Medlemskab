using System.Text;
using System.Text.Json;
using MedlemskabMicroservice.MedlemskabRepositories;
using MedlemskabMicroservice.Models;
using RabbitMQ.AMQP.Client;

namespace MedlemskabMicroservice.MedlemskabMessaging;

public class IdentityOprettetConsumer : BackgroundService
{
    private readonly IConnection _connection;
    private readonly IServiceScopeFactory _scopeFactory;

    public IdentityOprettetConsumer(IConnection connection, IServiceScopeFactory scopeFactory)
    {
        _connection = connection;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        IConsumer consumer = await _connection.ConsumerBuilder()
            .Queue("IdentityQueue")
            .MessageHandler(async (ctx, msg) =>
            {
                try
                {
                    string json = Encoding.UTF8.GetString(msg.Body());
                    Console.WriteLine($"Besked modtaget: {json}");

                    // Deserialiserer med CaseInsensitive, så "id" og "Id" begge virker
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var evt = JsonSerializer.Deserialize<OpretEvent>(json, options);

                    if (evt is not null && evt.Id != Guid.Empty)
                    {
                        using var scope = _scopeFactory.CreateScope();
                        var medlemRepo = scope.ServiceProvider.GetRequiredService<IMedlemskabRepository>();

                        // Opretter nyt Medlemskab-objekt ud fra det modtagne Id
                        var nytMedlem = new Medlemskab
                        {
                            MedlemsId = evt.Id,
                            Navn =  evt.FullName,
                            KontaktOplysninger = new KontaktOplysninger
                            {
                                Email =  evt.Email,
                            }
                           
                        };

                        await medlemRepo.OpretNytMedlemAsync(nytMedlem);
                        Console.WriteLine($"Medlem oprettet i MongoDB med Id: {evt.Id}");
                    }

                    ctx.Accept();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Fejl ved oprettelse af medlem: {ex.Message}");
                    
                }
            })
            .BuildAndStartAsync();

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    // Kun Id modtages nu i beskeden
    public record OpretEvent(Guid Id, string FullName, string Email);
}