namespace MedlemskabMicroservice.MedlemskabMessaging;

public interface IRabbitMqPublisher
{
    Task PublishAsync<T>(T message, string queue);
}