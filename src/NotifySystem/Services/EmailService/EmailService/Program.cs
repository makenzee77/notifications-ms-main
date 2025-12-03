using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using EmailService.Infrastructure.Configuration;
using EmailService.Infrastructure.Services;
using EmailService.Infrastructure.RabbitMQ;
using EmailService;

var builder = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((context, config) =>
    {
        config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
              .AddEnvironmentVariables();
    })
    .UseSerilog((context, logger) =>
    {
        logger.MinimumLevel.Information()
              .WriteTo.Console();
    })
    .ConfigureServices((context, services) =>
    {
        var emailSettings = context.Configuration.GetSection("EmailSettings").Get<EmailSettings>();
        var rabbitMqSettings = context.Configuration.GetSection("RabbitMq").Get<RabbitMqSettings>();

        services.AddSingleton(emailSettings);
        services.AddSingleton(rabbitMqSettings);
        services.AddSingleton<IEmailSender, EmailSender>();
        services.AddSingleton<IRabbitMqConsumer, RabbitMqConsumer>();

        services.AddHostedService<EmailServiceWorker>();
    });

var host = builder.Build();
await host.RunAsync();
