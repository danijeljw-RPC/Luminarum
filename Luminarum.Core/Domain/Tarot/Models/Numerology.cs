using System.Text.Json.Serialization;
namespace Luminarum.Core.Domain.Tarot.Models;
public class Numerology
{
    [JsonPropertyName("number")]
    public int Number { get; set; }

    [JsonPropertyName("root")]
    public int Root { get; set; }
}