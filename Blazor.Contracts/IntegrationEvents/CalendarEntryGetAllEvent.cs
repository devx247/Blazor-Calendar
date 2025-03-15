using MassTransit;

namespace Blazor.Contracts.IntegrationEvents;

[EntityName(Exchanges.CalendarEntryGetAllFanoutExchange)]
public sealed record CalendarEntryGetAllEvent(int[] FetchedIds) : CorrelatedBy<Guid>
{
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime CreateOnUtc { get; } = DateTime.UtcNow;
    public Guid CorrelationId { get; }
}