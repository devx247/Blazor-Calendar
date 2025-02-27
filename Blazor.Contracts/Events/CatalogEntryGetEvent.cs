namespace Blazor.Contracts.Events;

public class CatalogEntryGetEvent
{
    public CatalogEntryGetEvent(int[] fetchedIds)
    {
        Id = Guid.NewGuid();
        FetchedIds = fetchedIds;
        CreateOnUtc = DateTime.UtcNow;
    }

    public Guid Id { get; }
    public int[] FetchedIds { get; }
    public DateTime CreateOnUtc { get; }
}