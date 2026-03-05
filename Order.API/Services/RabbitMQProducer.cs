using System.Text;
using RabbitMQ.Client;

namespace Order.API.Services;

public class RabbitMQProducer : IRabbitMQProducer
{
    private readonly IConnectionFactory _connectionFactory;
    private IConnection? _connection;
    
    public RabbitMQProducer(IConfiguration configuration)
    {
        _connectionFactory = new ConnectionFactory
        {
            HostName = configuration["RabbitMQ:HostName"],
        };
    }
    
    public async Task PublishAsync(string message)
    {
        _connection =  await _connectionFactory.CreateConnectionAsync();
        var channel = await _connection.CreateChannelAsync();

        await channel.QueueDeclareAsync("queueName", true, false, false );
        
        await channel.BasicPublishAsync(
            string.Empty, 
            "queueName", 
            false, 
            Encoding.UTF8.GetBytes(message));
    }
}