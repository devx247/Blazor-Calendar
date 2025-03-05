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
        cfg.Host("localhost", "/", h =>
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