namespace EmailService.Application.DTOs
{
    public class NotificationDto
    {
        public Guid Id { get; set; }
        public string RecipientEmail { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public string NotificationType { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
