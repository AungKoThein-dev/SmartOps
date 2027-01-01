using Azure.Messaging.ServiceBus;
using SmartOps.Notification.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();
builder.AddRabbitMQClient("rabbitmq");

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