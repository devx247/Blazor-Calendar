namespace Blazor.Contracts.IntegrationEvents;

public sealed record CalendarEntryGetAllEvent(int[] FetchedIds)
{
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime CreateOnUtc { get; } = DateTime.UtcNow;
}