using System.Text.Json;
using Blazor.Contracts.Events;
using MassTransit;

namespace Blazor.UI.Events;

public sealed class CalendarEntryCreatedConsumer : IConsumer<CalendarEntryCreatedEvent>
{
    public Task Consume(ConsumeContext<CalendarEntryCreatedEvent> context)
    {
        var createdId = context.Message.Id;
        var jsonMessage = JsonSerializer.Serialize(context.Message);
        Console.WriteLine(
            $"MessageBus - {nameof(CalendarEntryCreatedEvent)} received: new Id: {createdId} body: {jsonMessage}");
        return Task.CompletedTask;
    }
}