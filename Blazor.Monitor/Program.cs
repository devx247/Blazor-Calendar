using Bazor.Monitor;
using Blazor.Contracts.IntegrationEvents;
using Blazor.Monitor.IntegrationEvents;
using MassTransit;
using MassTransit.Metadata;
using RabbitMQ.Client;

var builder = Host.CreateApplicationBuilder(args);

#region Add Event Bus

builder.Services.AddMassTransit(busConfigurator =>
{
    busConfigurator.SetKebabCaseEndpointNameFormatter();

    busConfigurator.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(HostMetadataCache.IsRunningInContainer ? "rabbitmq" : "localhost", "/", h =>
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

builder.Services.AddOptions<MassTransitHostOptions>()
    .Configure(options =>
    {
        options.WaitUntilStarted = true;
        options.StartTimeout = TimeSpan.FromSeconds(30);
        options.StopTimeout = TimeSpan.FromSeconds(60);
    });

#endregion

//builder.Services.AddHostedService<Worker>();

var host = builder.Build();

ILogger logger = host.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("Starting up!");

host.Run();