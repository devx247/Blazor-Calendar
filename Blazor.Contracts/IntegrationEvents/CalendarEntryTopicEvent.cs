using MassTransit;

namespace Blazor.Contracts.IntegrationEvents;

public record CalendarEntryTopicEvent(int Id, string Topic) : CorrelatedBy<Guid>
{
    public Guid CorrelationId { get; }
}