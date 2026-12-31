using SmartOps.AI.Worker;

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();
builder.AddRabbitMQClient("rabbitmq");
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
