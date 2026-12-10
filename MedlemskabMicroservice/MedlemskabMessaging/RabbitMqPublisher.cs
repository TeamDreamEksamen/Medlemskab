using System.Text;
using System.Text.Json;
using RabbitMQ.AMQP.Client;
using RabbitMQ.AMQP.Client.Impl;

namespace MedlemskabMicroservice.MedlemskabMessaging;

public class RabbitMqPublisher : IRabbitMqPublisher
{
    private readonly ILogger<RabbitMqPublisher> _logger;
    private readonly IConnection _connection;

    public RabbitMqPublisher(ILogger<RabbitMqPublisher> logger, IConnection connection)
    {
        _logger = logger;
        _connection = connection;
    }
    
    public async Task PublishAsync<T>(T message, string queue)
    {
        IPublisher publisher = await _connection.PublisherBuilder().Queue(queue).BuildAsync();
        try
        {
            string json = JsonSerializer.Serialize(message);
            var amqpMessage = new AmqpMessage(Encoding.UTF8.GetBytes(json));
            await publisher.PublishAsync(amqpMessage);
            _logger.LogInformation($"Besked sendt til køen: {json}", queue);
        
        }
        finally
        {
            await publisher.CloseAsync();
        }
    }
}