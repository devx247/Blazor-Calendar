using System.Text.Json;
using Blazor.Contracts.IntegrationEvents;
using MassTransit;

namespace Blazor.UI.IntegrationEvents;

public class CalendarEntryRegularTopicUiConsumer : IConsumer<CalendarEntryTopicEvent>
{
    public Task Consume(ConsumeContext<CalendarEntryTopicEvent> context)
    {
        var jsonMessage = JsonSerializer.Serialize(context.Message);
        Console.WriteLine($"MessageBus Ui - {nameof(CalendarEntryTopicEvent)} received: {jsonMessage}");
        return Task.CompletedTask;
    }
}