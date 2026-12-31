using Microsoft.EntityFrameworkCore;
using SmartOps.Audit.Worker;
using SmartOps.Infrastructure.Persistence;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();
builder.AddRabbitMQClient("rabbitmq");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("smartopsdb")));

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();