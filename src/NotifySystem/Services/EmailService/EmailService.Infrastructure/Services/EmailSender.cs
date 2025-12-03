using MailKit.Net.Smtp;
using MimeKit;
using Microsoft.Extensions.Logging;
using EmailService.Infrastructure.Configuration;

namespace EmailService.Infrastructure.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly EmailSettings _settings;
        private readonly ILogger<EmailSender> _logger;

        public EmailSender(EmailSettings settings, ILogger<EmailSender> logger)
        {
            _settings = settings;
            _logger = logger;
        }
        
        public async Task SendEmailAsync(string recipientEmail, string subject, string body)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("Notifications System", _settings.SenderEmail));
                message.To.Add(new MailboxAddress("", recipientEmail));
                message.Subject = subject;
                message.Body = new TextPart("html") { Text = body };

                using (var client = new SmtpClient())
                {
                // Используем STARTTLS вместо SSL
                    await client.ConnectAsync(_settings.SmtpServer, _settings.SmtpPort, MailKit.Security.SecureSocketOptions.StartTls);
                    await client.AuthenticateAsync(_settings.SenderEmail, _settings.SenderPassword);
                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                 }

                _logger.LogInformation($"✅ Email успешно отправлено: {recipientEmail}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Ошибка отправки email: {ex.Message}");
                throw;
            }
        }

    }
}
