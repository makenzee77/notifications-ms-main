namespace NotifySystem.Infrastructure.Messaging;

public class RabbitMqSettings
{
    public string Host { get; set; } = "";
    public int Port { get; set; }
    public string User { get; set; } = "";
    public string Password { get; set; } = "";
    public string VHost { get; set; } = "";
}