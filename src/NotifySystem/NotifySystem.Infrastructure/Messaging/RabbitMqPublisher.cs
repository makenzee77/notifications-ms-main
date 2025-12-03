using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

namespace NotifySystem.Infrastructure.Messaging;

public class RabbitMqPublisher : IEventPublisher
{
    private readonly RabbitMqConnection _connection;

    public RabbitMqPublisher(RabbitMqConnection connection)
    {
        _connection = connection;
    }

    public Task PublishAsync<TEvent>(TEvent @event, string queueName, CancellationToken cancellationToken = default) where TEvent : class
    {
        using var channel = _connection.CreateChannel();
        
        channel.QueueDeclare(
            queue: queueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );

        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(@event));
        
        channel.BasicPublish(
            exchange: "",
            routingKey: queueName,
            basicProperties: null,
            body: body
        );
    
        return Task.CompletedTask;
    }
}