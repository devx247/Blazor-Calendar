using System.Text.Json;
using Blazor.Contracts.IntegrationEvents;
using MassTransit;

namespace Blazor.UI.IntegrationEvents;

public sealed class CalendarEntryGetAllConsumer : IConsumer<CalendarEntryGetAllEvent>
{
    public Task Consume(ConsumeContext<CalendarEntryGetAllEvent> context)
    {
        var jsonMessage = JsonSerializer.Serialize(context.Message);
        Console.WriteLine($"MessageBus - {nameof(CalendarEntryGetAllEvent)} received: {jsonMessage}");
        return Task.CompletedTask;
    }
}