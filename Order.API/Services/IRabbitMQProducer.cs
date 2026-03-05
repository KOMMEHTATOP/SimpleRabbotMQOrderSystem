namespace Order.API.Services;

public interface IRabbitMQProducer
{
    Task PublishAsync(string message);
}