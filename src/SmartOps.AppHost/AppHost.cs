var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithImageTag("17.6")
    .WithDataVolume()
    .AddDatabase("smartopsdb");

var redis = builder.AddRedis("redis");

var useAzureServiceBus = builder.Configuration["Messaging:Provider"] == "AzureServiceBus";

IResourceBuilder<IResourceWithConnectionString> messaging;
if (useAzureServiceBus)
{
    messaging = builder.AddAzureServiceBus("servicebus")
        .AddTopic("smartops-events", new[] { "audit", "notification", "ai" });
}
else
{
    messaging = builder.AddRabbitMQ("rabbitmq");
}

var identityApi = builder.AddProject<Projects.SmartOps_Identity_Api>("identity-api")
    .WithReference(postgres)
    .WithReference(redis)
    .WaitFor(postgres);

var ticketApi = builder.AddProject<Projects.SmartOps_Ticket_Api>("ticket-api")
    .WithReference(postgres)
    .WithReference(redis)
    .WithReference(messaging)
    .WithReference(identityApi)
    .WaitFor(postgres)
    .WaitFor(messaging);

var notificationWorker = builder.AddProject<Projects.SmartOps_Notification_Worker>("notification-worker")
    .WithReference(messaging)
    .WithReference(postgres)
    .WaitFor(postgres)
    .WaitFor(messaging);

var auditWorker = builder.AddProject<Projects.SmartOps_Audit_Worker>("audit-worker")
    .WithReference(messaging)
    .WithReference(postgres)
    .WaitFor(postgres)
    .WaitFor(messaging);

var aiWorker = builder.AddProject<Projects.SmartOps_AI_Worker>("ai-worker")
    .WithReference(messaging)
    .WithReference(postgres)
    .WaitFor(postgres)
    .WaitFor(messaging);

builder.Build().Run();