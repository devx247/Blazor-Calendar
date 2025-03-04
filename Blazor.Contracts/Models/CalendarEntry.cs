namespace Blazor.Contracts.Models;

public partial class CalendarEntry
{
	public int Id { get; set; }

	public string? Description { get; set; }

	public string? Title { get; set; }

	public string? ShortDescription { get; set; }

	public string? LongDescription { get; set; }

	public DateTime? From { get; set; }

	public DateTime? To { get; set; }

	public int? LocationId { get; set; }

	public bool? Deleted { get; set; }

	public DateTime ChangedAt { get; set; }

	public byte[]? Photo { get; set; }

	public string? PhotoTitle { get; set; }

	public virtual Location Location { get; set; } = null!;
}