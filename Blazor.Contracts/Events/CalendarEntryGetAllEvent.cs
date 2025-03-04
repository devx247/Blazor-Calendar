namespace Blazor.Contracts.Events;

public sealed record CalendarEntryGetAllEvent(int[] FetchedIds)
{
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime CreateOnUtc { get; } = DateTime.UtcNow;
}