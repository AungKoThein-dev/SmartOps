var builder = DistributedApplication.CreateBuilder(args);

// Infrastructure resources
var postgres = builder.AddPostgres("postgres")
    .WithImageTag("17.6")
    .WithDataVolume()
    .AddDatabase("smartopsdb");

var redis = builder.AddRedis("redis");

var rabbit = builder.AddRabbitMQ("rabbitmq");

// APIs
var identityApi = builder.AddProject<Projects.SmartOps_Identity_Api>("identity-api")
    .WithReference(postgres)
    .WithReference(redis)
    .WithReference(rabbit)
    .WaitFor(postgres);

var ticketApi = builder.AddProject<Projects.SmartOps_Ticket_Api>("ticket-api")
    .WithReference(postgres)
    .WithReference(redis)
    .WithReference(rabbit)
    .WithReference(identityApi);

// Workers
var notificationWorker = builder.AddProject<Projects.SmartOps_Notification_Worker>("notification-worker")
    .WithReference(rabbit)
    .WithReference(postgres)
    .WaitFor(rabbit);

var auditWorker = builder.AddProject<Projects.SmartOps_Audit_Worker>("audit-worker")
    .WithReference(rabbit)
    .WithReference(postgres)
    .WaitFor(rabbit);

var aiWorker = builder.AddProject<Projects.SmartOps_AI_Worker>("ai-worker")
    .WithReference(rabbit)
    .WithReference(postgres)
    .WaitFor(rabbit);

builder.Build().Run();