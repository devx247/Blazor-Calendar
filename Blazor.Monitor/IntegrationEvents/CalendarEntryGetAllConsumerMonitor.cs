using System.Text.Json;
using Blazor.Contracts.IntegrationEvents;
using MassTransit;

namespace Blazor.Monitor.IntegrationEvents;

public class CalendarEntryGetAllConsumerMonitor : IConsumer<CalendarEntryGetAllEvent>
{
    public Task Consume(ConsumeContext<CalendarEntryGetAllEvent> context)
    {
        var jsonMessage = JsonSerializer.Serialize(context.Message);
        Console.WriteLine($"MessageBus Monitor - {nameof(CalendarEntryGetAllEvent)} received: {jsonMessage}");
        return Task.CompletedTask;
    }
}