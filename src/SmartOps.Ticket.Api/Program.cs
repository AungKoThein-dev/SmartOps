using Azure.Messaging.ServiceBus;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SmartOps.Application.Common.Interfaces;
using SmartOps.Application.Tickets.Commands.CreateTicket;
using SmartOps.Core.Interfaces;
using SmartOps.Infrastructure.Caching;
using SmartOps.Infrastructure.Messaging;
using SmartOps.Infrastructure.Persistence;
using SmartOps.Infrastructure.Persistence.Repositories;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var jwt = builder.Configuration.GetSection("Jwt");
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwt["Issuer"],
            ValidAudience = jwt["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!))
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(CreateTicketCommand).Assembly));

// RabbitMQ connection (injected by Aspire via ConnectionStrings:rabbitmq)
builder.AddRabbitMQClient("rabbitmq");

// Redis + IDistributedCache
builder.AddRedisClient("redis");
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("redis");
});

// EF Core (connection string will be injected later via Aspire)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("smartopsdb")));

// Repositories & Messaging
builder.Services.AddScoped<ITicketRepository, TicketRepository>();

var messagingProvider = builder.Configuration["Messaging:Provider"] ?? "RabbitMQ";

if (messagingProvider.Equals("AzureServiceBus", StringComparison.OrdinalIgnoreCase))
{
    var sbConnection = builder.Configuration.GetConnectionString("servicebus")
        ?? throw new InvalidOperationException("Missing ConnectionStrings:servicebus for Azure Service Bus.");

    builder.Services.AddSingleton(new ServiceBusClient(sbConnection));
    builder.Services.AddSingleton<IMessagePublisher, AzureServiceBusPublisher>();
}
else
{
    builder.AddRabbitMQClient("rabbitmq");
    builder.Services.AddSingleton<IMessagePublisher, RabbitMqPublisher>();
}

builder.Services.AddSingleton<ICacheService, RedisCacheService>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    // Swagger UI
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();