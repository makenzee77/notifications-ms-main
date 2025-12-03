using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace NotifySystem.Infrastructure.Messaging;

public abstract class RabbitMqConsumer<TEvent> : IDisposable where TEvent : class
{
    private readonly RabbitMqConnection _connection;
    private readonly IModel _channel;
    private readonly string _exchangeName;
    private readonly string _queueName;

    protected RabbitMqConsumer(RabbitMqConnection connection, string serviceName)
    {
        _connection = connection;
        _channel = _connection.CreateChannel();
        _exchangeName = typeof(TEvent).Name;
        _queueName = serviceName;
        
        SetupQueue();
    }

    private void SetupQueue()
    {
        _channel.ExchangeDeclare(
            exchange: _exchangeName,
            type: ExchangeType.Fanout,
            durable: true,
            autoDelete: false
        );
        
        _channel.QueueDeclare(
            queue: _queueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );
        
        _channel.QueueBind(
            queue: _queueName,
            exchange: _exchangeName,
            routingKey: ""
        );
    }

    public void StartConsuming()
    {
        var consumer = new EventingBasicConsumer(_channel);
        
        consumer.Received += async (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);
            
            try
            {
                var eventData = JsonSerializer.Deserialize<TEvent>(message);
                if (eventData != null)
                {
                    await ProcessMessage(eventData);
                    _channel.BasicAck(ea.DeliveryTag, false);
                }
            }
            catch (Exception ex)
            {
                _channel.BasicNack(ea.DeliveryTag, false, false);
            }
        };

        _channel.BasicConsume(
            queue: _queueName,
            autoAck: false,
            consumer: consumer
        );
    }

    protected abstract Task ProcessMessage(TEvent eventData);

    public void Dispose()
    {
        _channel?.Dispose();
    }
}