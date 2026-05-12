using System.Text.Json.Serialization;

namespace ProductAssistant.Domain.Entities;

public class AttributeItem
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("value")]
    public object? Value { get; set; }

    [JsonPropertyName("unit")]
    public string? Unit { get; set; }

    [JsonPropertyName("symbol")]
    public string? Symbol { get; set; }
}