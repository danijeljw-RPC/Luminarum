using System.Text.Json.Serialization;
namespace Luminarum.Core.Domain.Tarot.Models;
public class MeaningsContextual
{
    [JsonPropertyName("career")]
    public required string Career { get; set; }

    [JsonPropertyName("love")]
    public required string Love { get; set; }

    [JsonPropertyName("finance")]
    public required string Finance { get; set; }

    [JsonPropertyName("health")]
    public required string Health { get; set; }
}