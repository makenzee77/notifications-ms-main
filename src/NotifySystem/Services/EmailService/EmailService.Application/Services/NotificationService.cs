using Microsoft.Extensions.Logging;
using EmailService.Application.DTOs;

namespace EmailService.Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(ILogger<NotificationService> logger)
        {
            _logger = logger;
        }

        public async Task ProcessNotificationAsync(NotificationDto notification)
        {
            try
            {
                _logger.LogInformation($"Processing notification {notification.Id} for {notification.RecipientEmail}");
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error processing notification: {ex.Message}");
                throw;
            }
        }
    }
}
