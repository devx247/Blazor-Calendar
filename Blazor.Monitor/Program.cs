using Bazor.Monitor;
using Bazor.Monitor.IntegrationEvents;
using MassTransit;

var builder = Host.CreateApplicationBuilder(args);

#region Add Event Bus

builder.Services.AddMassTransit(busConfigurator =>
{
    busConfigurator.SetKebabCaseEndpointNameFormatter();

    busConfigurator.UsingRabbitMq((context, cfg) =>
    {
#if RELEASE // use-case: docker image running in k8s cluster
            var rabbitmqHostname = "rabbitmq";
#endif

#if DEBUG // use-case: application running locally 
        var rabbitmqHostname = "localhost";
#endif

#if DEBUG_DOCKER // use-case: infrastructure running locally with docker-compose
            var rabbitmqHostname = "localhost";
#endif

        cfg.Host(rabbitmqHostname, "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });
        cfg.ConfigureEndpoints(context);
    });

    busConfigurator.AddConsumer<CalendarEntryGetAllConsumerMonitor>();
});

#endregion

//builder.Services.AddHostedService<Worker>();

var host = builder.Build();

ILogger logger = host.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("Starting up!");

host.Run();