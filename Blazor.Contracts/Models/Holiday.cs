namespace Blazor.Contracts.Models;

public record Holiday
{
	public int Id { get; set; }
	public DateTimeOffset Date { get; init; }
	public string? LocalName { get; set; }
	public string? Name { get; set; }
	public string? CountryCode { get; set; }
}