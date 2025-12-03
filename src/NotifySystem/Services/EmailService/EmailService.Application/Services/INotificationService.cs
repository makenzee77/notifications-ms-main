using EmailService.Application.DTOs;

namespace EmailService.Application.Services
{
    public interface INotificationService
    {
        Task ProcessNotificationAsync(NotificationDto notification);
    }
}
