using System.Text.Json.Serialization;

namespace Blazor.UI.Messages;

public record PostMessageDetailView
{
	[JsonPropertyName("height")] public int Height { get; set; }
	[JsonPropertyName("width")] public int Width { get; set; }
	[JsonPropertyName("beforeScrollX")] public int BeforeScrollX { get; set; }
	[JsonPropertyName("beforeScrollY")] public int BeforeScrollY { get; set; }
	[JsonPropertyName("afterScrollX")] public int AfterScrollX { get; set; }
	[JsonPropertyName("afterScrollY")] public int AfterScrollY { get; set; }
}