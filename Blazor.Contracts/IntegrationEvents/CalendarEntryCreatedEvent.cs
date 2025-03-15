using MassTransit;

namespace Blazor.Contracts.IntegrationEvents;

[EntityName(Exchanges.CalendarEntryCreateFanoutExchange)]
public sealed record CalendarEntryCreatedEvent(int Id): CorrelatedBy<Guid>
{
    public Guid CorrelationId { get; }
}