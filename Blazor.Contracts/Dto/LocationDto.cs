namespace Blazor.Contracts.Dto;

public record LocationDto
{
	public int Id { get; set; }
	public string? Street { get; init; }
    public string? ZipCode { get; init; }
    public string? LocationName { get; init; }
    public string? Name { get; set; }
    public string? PhoneNumber { get; init; }
    public string? Email { get; init; }
    public string? Website { get; init; }
    public bool? MapDisplay { get; set; }
}