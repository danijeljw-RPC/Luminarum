using System.Text.Json.Serialization;
namespace Luminarum.Core.Domain.Tarot.Models;
public class Timing
{
    [JsonPropertyName("season")]
    public string? Season { get; set; }
}