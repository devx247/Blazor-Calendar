namespace Blazor.Contracts.Models;

public partial class Location
{
    public int Id { get; set; }

    public string? Description { get; set; }

    public string? Title { get; set; }

    public string? Street { get; set; }

    public string? LocationName { get; set; }

    public string? ZipCode { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Website { get; set; }

    public bool? ShowMap { get; set; }

    public bool? Deleted { get; set; }

    public DateTime ChangedAt { get; set; }

    public string? Email { get; set; }

    public virtual ICollection<CalendarEntry> OpeningEvents { get; set; } = new List<CalendarEntry>();
}
