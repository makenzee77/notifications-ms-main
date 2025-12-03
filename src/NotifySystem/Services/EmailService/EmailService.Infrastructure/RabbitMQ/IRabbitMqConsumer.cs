namespace EmailService.Infrastructure.RabbitMQ
{
    public interface IRabbitMqConsumer
    {
        Task StartListeningAsync(CancellationToken cancellationToken);
    }
}
