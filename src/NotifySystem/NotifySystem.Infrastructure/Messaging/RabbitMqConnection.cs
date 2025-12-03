using RabbitMQ.Client;

namespace NotifySystem.Infrastructure.Messaging;

public class RabbitMqConnection
{
    private readonly IConnection _connection;
    public IModel CreateChannel() => _connection.CreateModel();

    public RabbitMqConnection(string host, int port, string user, string password, string vhost)
    {
        var factory = new ConnectionFactory
        {
            HostName = host,
            Port = port,
            UserName = user,
            Password = password,
            VirtualHost = vhost
        };
        
        _connection = factory.CreateConnection();
    }
}