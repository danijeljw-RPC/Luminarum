using System.Text.Json.Serialization;
using Luminarum.Core.Domain.Tarot.Models.Enums;
namespace Luminarum.Core.Domain.Tarot.Models;
public class ElementalDignities
{
    [JsonPropertyName("element")]
    public Element Element { get; set; }

    [JsonPropertyName("friendly")]
    public List<Element>? Friendly { get; set; }

    [JsonPropertyName("opposing")]
    public List<Element>? Opposing { get; set; }
}