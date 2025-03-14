using Bazor.Monitor;
using Blazor.Contracts.IntegrationEvents;
using Blazor.Monitor.IntegrationEvents;
using MassTransit;
using RabbitMQ.Client;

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

        #region CalendarEntryTopicEvent sent to a Topic Exchange

        cfg.ReceiveEndpoint(Queues.RegularCalendarEventsForMonitor, x =>
        {
            x.ConfigureConsumeTopology = false; // This prevents MassTransit from automatically binding
            x.Consumer<CalendarEntryRegularTopicMonitor>();
            x.Bind(Exchanges.CalendarTopicExchange, s =>
            {
                s.RoutingKey = Topics.Regular; // Make sure this matches the publisher’s routing key
                s.ExchangeType = ExchangeType.Topic;
            });
        });

        #endregion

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