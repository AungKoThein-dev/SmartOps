using Azure.Messaging.ServiceBus;
using Microsoft.EntityFrameworkCore;
using SmartOps.Audit.Worker;
using SmartOps.Infrastructure.Persistence;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();
builder.AddRabbitMQClient("rabbitmq");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("smartopsdb")));

// Azure Service Bus client (only needed if provider is AzureServiceBus, but safe to register conditionally)
var messagingProvider = builder.Configuration["Messaging:Provider"] ?? "RabbitMQ";
if (messagingProvider.Equals("AzureServiceBus", StringComparison.OrdinalIgnoreCase))
{
    var sbConn = builder.Configuration.GetConnectionString("servicebus")
        ?? throw new InvalidOperationException("Missing ConnectionStrings:servicebus");
    builder.Services.AddSingleton(new ServiceBusClient(sbConn));
}

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();