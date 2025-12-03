using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using EmailService.Infrastructure.RabbitMQ;

namespace EmailService
{
    public class EmailServiceWorker : BackgroundService
    {
        private readonly IRabbitMqConsumer _consumer;
        private readonly ILogger<EmailServiceWorker> _logger;

        public EmailServiceWorker(IRabbitMqConsumer consumer, ILogger<EmailServiceWorker> logger)
        {
            _consumer = consumer;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("🚀 Email Service запускается...");
            await _consumer.StartListeningAsync(stoppingToken);
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("🛑 Email Service остановлена");
            await base.StopAsync(cancellationToken);
        }
    }
}
