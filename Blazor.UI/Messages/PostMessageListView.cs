using System.Text.Json.Serialization;

namespace Blazor.UI.Messages;

public record PostMessageListView
{
	[JsonPropertyName("height")] public int Height { get; set; }
	[JsonPropertyName("width")] public int Width { get; set; }
}