using System.Text.Json.Serialization;
using Luminarum.Core.Domain.Tarot.Models.Enums;

namespace Luminarum.Core.Domain.Tarot.Models;

public class TarotCard
{
    [JsonPropertyName("id")]
    public int Id { get; set; } = 0;

    [JsonPropertyName("name")]
    public required string Name { get; set; }

    [JsonPropertyName("arcana")]
    public Arcana Arcana { get; set; }

    [JsonPropertyName("suit")]
    public Suit? Suit { get; set; }

    [JsonPropertyName("number")]
    public required string Number { get; set; }

    [JsonPropertyName("element")]
    public Element Element { get; set; }

    [JsonPropertyName("astrology")]
    public Astrology Astrology { get; set; }

    [JsonPropertyName("keywords_upright")]
    public List<string> KeywordsUpright { get; set; } = new();

    [JsonPropertyName("keywords_reversed")]
    public List<string> KeywordsReversed { get; set; } = new();

    [JsonPropertyName("meaning_upright")]
    public required string MeaningUpright { get; set; }

    [JsonPropertyName("meaning_reversed")]
    public required string MeaningReversed { get; set; }

    [JsonPropertyName("symbolism")]
    public required string Symbolism { get; set; }

    [JsonPropertyName("description")]
    public required string Description { get; set; }

    [JsonPropertyName("numerology")]
    public required Numerology Numerology { get; set; }

    [JsonPropertyName("hebrew_letter")]
    public string? HebrewLetter { get; set; }

    [JsonPropertyName("hebrew_symbol")]
    public string? HebrewSymbol { get; set; }

    [JsonPropertyName("archetype")]
    public string? Archetype { get; set; }

    [JsonPropertyName("elemental_dignities")]
    public required ElementalDignities ElementalDignities { get; set; }

    [JsonPropertyName("colours")]
    public string? Colours { get; set; }

    [JsonPropertyName("animals")]
    public List<string>? Animals { get; set; } = new();

    [JsonPropertyName("direction")]
    public Direction? Direction { get; set; }

    [JsonPropertyName("yes_no")]
    public YesNo YesNo { get; set; }

    [JsonPropertyName("timing")]
    public Timing? Timing { get; set; }

    [JsonPropertyName("planet")]
    public Planet Planet { get; set; }

    [JsonPropertyName("zodiac_sign")]
    public Astrology? ZodiacSign { get; set; }

    [JsonPropertyName("metal")]
    public string? Metal { get; set; }

    [JsonPropertyName("planet_day")]
    public PlanetDay? PlanetDay { get; set; }

    [JsonPropertyName("planet_symbol")]
    public string? PlanetSymbol { get; set; }

    [JsonPropertyName("associated_gemstones")]
    public List<string>? AssociatedGemstones { get; set; } = new();

    [JsonPropertyName("associated_herbs")]
    public List<string>? AssociatedHerbs { get; set; } = new();

    [JsonPropertyName("associated_incense")]
    public List<string>? AssociatedIncense { get; set; } = new();

    [JsonPropertyName("playing_card")]
    public string? PlayingCard { get; set; }

    [JsonPropertyName("notes_extended")]
    public required string NotesExtended { get; set; }

    [JsonPropertyName("meanings_contextual")]
    public required MeaningsContextual MeaningsContextual { get; set; }

    [JsonPropertyName("reflective_questions")]
    public List<string>? ReflectiveQuestions { get; set; } = new();

    [JsonPropertyName("affirmation")]
    public required string Affirmation { get; set; }
}
