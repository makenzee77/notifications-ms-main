using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using NotifySystem.Application.Features.Notifications;
using NotifySystem.Core.Domain.Entities;
using NotifySystem.Core.Domain.Repositories;
using NotifySystem.Core.Domain.SharedKernel.Storage;
using NotifySystem.Core.Domain.SharedKernel.Storage.Implementation;
using NotifySystem.Infrastructure.Messaging;
using NotifySystem.Infrastructure.Persistance.DataStorage;
using NotifySystem.Infrastructure.Persistance.DataStorage.Repositories;
using NotifySystem.Infrastructure.Persistance.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddControllers();

builder.Services.AddDbContext<NotifyDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.RegisterRepository<IRecipientRepository, IReadonlyRepository<Recipient>, RecipientRepository>();
builder.Services.RegisterRepository<INotificationRepository, IReadonlyRepository<Notification>, NotificationRepository>();

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(SendNotificationCommand).Assembly);
});

builder.Services.Configure<RabbitMqSettings>(
    builder.Configuration.GetSection("RabbitMQ"));

builder.Services.AddSingleton<RabbitMqConnection>(sp =>
{
    var opt = sp.GetRequiredService<IOptions<RabbitMqSettings>>().Value;
    return new RabbitMqConnection(opt.Host, opt.Port, opt.User, opt.Password, opt.VHost);
});

builder.Services.AddScoped<IEventPublisher, RabbitMqPublisher>(); 

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors("AllowAll");
}

app.UseHttpsRedirection();
app.UseRouting();
app.MapControllers();

app.Run();
