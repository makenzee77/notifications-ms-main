namespace EmailService.Domain.Events
{
    public class NotificationCreatedEvent
    {
        public Guid Id { get; set; }
        public required string RecipientEmail { get; set; }
        public required string Subject { get; set; }
        public required string Body { get; set; }
        public required string NotificationType { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
