using System.Text.Json;
using Blazor.Contracts.Events;
using MassTransit;

namespace Blazor.UI.Events;

public class CatalogEntryGetConsumer : IConsumer<CatalogEntryGetEvent>
{
    public Task Consume(ConsumeContext<CatalogEntryGetEvent> context)
    {
        var jsonMessage = JsonSerializer.Serialize(context.Message);
        Console.WriteLine($"MessageBus - {nameof(CatalogEntryGetEvent)} received: {jsonMessage}");
        return Task.CompletedTask;
    }
}