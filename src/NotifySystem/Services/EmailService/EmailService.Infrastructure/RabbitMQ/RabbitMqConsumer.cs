using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using EmailService.Domain.Events;
using EmailService.Infrastructure.Configuration;
using EmailService.Infrastructure.Services;

namespace EmailService.Infrastructure.RabbitMQ
{
    public class RabbitMqConsumer : IRabbitMqConsumer
    {
        private readonly RabbitMqSettings _settings;
        private readonly IEmailSender _emailSender;
        private readonly ILogger<RabbitMqConsumer> _logger;
        private IConnection? _connection;
        private IChannel? _channel;

        public RabbitMqConsumer(RabbitMqSettings settings, IEmailSender emailSender, ILogger<RabbitMqConsumer> logger)
        {
            _settings = settings;
            _emailSender = emailSender;
            _logger = logger;
        }

        public async Task StartListeningAsync(CancellationToken cancellationToken)
        {
            try
            {
                var factory = new ConnectionFactory()
                {
                    HostName = _settings.Host,
                    Port = _settings.Port,
                    UserName = _settings.Username,
                    Password = _settings.Password,
                    VirtualHost = _settings.VHost
                };

                _connection = await factory.CreateConnectionAsync();
                _channel = await _connection.CreateChannelAsync();

                await _channel.QueueDeclareAsync(
                    queue: _settings.QueueName,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null);

                await _channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false);

                var consumer = new AsyncEventingBasicConsumer(_channel);

                consumer.ReceivedAsync += async (model, ea) =>
                {
                    await OnMessageReceivedAsync(ea);
                };

                await _channel.BasicConsumeAsync(
                    queue: _settings.QueueName,
                    autoAck: false,
                    consumerTag: "",
                    consumer: consumer);

                _logger.LogInformation($"🚀 Email Service слушает RabbitMQ на {_settings.Host}:{_settings.Port}");

                while (!cancellationToken.IsCancellationRequested)
                {
                    await Task.Delay(1000, cancellationToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Ошибка RabbitMQ: {ex.Message}");
            }
            finally
            {
                await DisposeAsync();
            }
        }

        private async Task OnMessageReceivedAsync(BasicDeliverEventArgs ea)
        {
            try
            {
                var body = ea.Body.ToArray();
                var json = Encoding.UTF8.GetString(body);
                var notification = JsonSerializer.Deserialize<NotificationCreatedEvent>(json);

                _logger.LogInformation($"📨 Получено сообщение: {notification?.Id}");

                if (notification?.NotificationType == "Email" && _channel != null)
                {
                    await _emailSender.SendEmailAsync(
                        notification.RecipientEmail ?? "",
                        notification.Subject ?? "",
                        notification.Body ?? ""
                    );

                    await _channel.BasicAckAsync(ea.DeliveryTag, false);
                    _logger.LogInformation($"✅ Сообщение обработано: {notification.Id}");
                }
                else if (_channel != null)
                {
                    _logger.LogWarning($"⚠️ Неподходящий тип уведомления: {notification?.NotificationType}");
                    await _channel.BasicNackAsync(ea.DeliveryTag, false, true);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Ошибка обработки сообщения: {ex.Message}");
                if (_channel != null)
                {
                    await _channel.BasicNackAsync(ea.DeliveryTag, false, true);
                }
            }
        }

        public async Task DisposeAsync()
        {
            if (_channel != null)
            {
                await _channel.CloseAsync();
                _channel.Dispose();
            }
            if (_connection != null)
            {
                await _connection.CloseAsync();
                _connection.Dispose();
            }
            _logger.LogInformation("🛑 RabbitMQ соединение закрыто");
        }
    }
}
