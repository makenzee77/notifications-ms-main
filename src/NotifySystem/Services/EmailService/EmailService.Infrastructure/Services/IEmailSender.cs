namespace EmailService.Infrastructure.Services
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string recipientEmail, string subject, string body);
    }
}
