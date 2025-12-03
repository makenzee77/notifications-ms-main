namespace EmailService.Domain.Models
{
    public class Notification
    {
        public Guid Id { get; set; }
        public string RecipientEmail { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public string NotificationType { get; set; } // "Email"
        public DateTime CreatedAt { get; set; }
        public bool IsSent { get; set; }
        public string? ErrorMessage { get; set; }

        public Notification() { }

        public Notification(Guid id, string recipientEmail, string subject, string body)
        {
            Id = id;
            RecipientEmail = recipientEmail;
            Subject = subject;
            Body = body;
            NotificationType = "Email";
            CreatedAt = DateTime.UtcNow;
            IsSent = false;
        }

        public void MarkAsSent()
        {
            IsSent = true;
        }

        public void MarkAsFailed(string errorMessage)
        {
            IsSent = false;
            ErrorMessage = errorMessage;
        }
    }
}
