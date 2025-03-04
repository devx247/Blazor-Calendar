using System.Text.Json;
using Blazor.Contracts.Events;
using MassTransit;

namespace Blazor.UI.Events;

public sealed class CalendarEntryGetAllConsumer : IConsumer<CalendarEntryGetAllEvent>
{
    public Task Consume(ConsumeContext<CalendarEntryGetAllEvent> context)
    {
        var jsonMessage = JsonSerializer.Serialize(context.Message);
        Console.WriteLine($"MessageBus - {nameof(CalendarEntryGetAllEvent)} received: {jsonMessage}");
        return Task.CompletedTask;
    }
}