namespace Blazor.Contracts.Dto
{
    public record CalendarEntryDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public virtual LocationDto Location { get; set; } = null!;
        public int Id { get; set; }
        public byte[]? Photo { get; set; }
        public string? PhotoTitle { get; set; }
        public string? ShortDescription { get; set; }
        public string? LongDescription { get; set; }
    }
}
