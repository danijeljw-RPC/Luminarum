// AppDbContext.cs
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

// Domain models
using Luminarum.Core.Domain.Tarot.Models;              // TarotCard, Numerology, ElementalDignities, MeaningsContextual, Timing
using Luminarum.Core.Domain.Tarot.Models.Enums;        // Arcana, Suit, Element, Direction, YesNo, Planet, PlanetDay, Astrology

namespace Luminarum.InfrastructureData;

public class AppDbContext : DbContext
{
    public DbSet<TarotCard> TarotCards => Set<TarotCard>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder b)
    {
        var e = b.Entity<TarotCard>();

        // key and index
        e.HasKey(x => x.Id);
        e.HasIndex(x => x.Name).IsUnique();

        // required scalar strings (match your 'required' keywords)
        e.Property(x => x.Name).IsRequired();
        e.Property(x => x.Name).IsRequired();
        e.Property(x => x.MeaningUpright).IsRequired();
        e.Property(x => x.MeaningReversed).IsRequired();
        e.Property(x => x.Symbolism).IsRequired();
        e.Property(x => x.Description).IsRequired();
        e.Property(x => x.NotesExtended).IsRequired();
        e.Property(x => x.Affirmation).IsRequired();

        // enums as strings in columns (no converts for lists needed)
        e.Property(x => x.Arcana).HasConversion<string>();
        e.Property(x => x.Suit).HasConversion<string>();
        e.Property(x => x.Element).HasConversion<string>();
        e.Property(x => x.Direction).HasConversion<string>();
        e.Property(x => x.YesNo).HasConversion<string>();   // non-nullable as you wanted
        e.Property(x => x.Planet).HasConversion<string>();
        e.Property(x => x.PlanetDay).HasConversion<string>();
        e.Property(x => x.Astrology).HasConversion<string>();
        e.Property(x => x.ZodiacSign).HasConversion<string>();   // stays as Astrology

        // List<string> properties -> JSONB (no custom converters)
        e.Property(x => x.KeywordsUpright).HasColumnType("jsonb");
        e.Property(x => x.KeywordsReversed).HasColumnType("jsonb");
        e.Property(x => x.Animals).HasColumnType("jsonb");
        e.Property(x => x.AssociatedGemstones).HasColumnType("jsonb");
        e.Property(x => x.AssociatedHerbs).HasColumnType("jsonb");
        e.Property(x => x.AssociatedIncense).HasColumnType("jsonb");
        e.Property(x => x.ReflectiveQuestions).HasColumnType("jsonb");
        // e.Property(x => x.Colours).HasColumnType("jsonb");

        // owned value object as single JSON (jsonb) columns
        e.OwnsOne(x => x.Numerology).ToJson();
        e.OwnsOne(x => x.MeaningsContextual).ToJson();
        e.OwnsOne(x => x.Timing).ToJson();

        // ELementalDignities as JSON too (handles List<Elemenet> without any converters)
        e.OwnsOne(x => x.ElementalDignities, o =>
        {
            o.ToJson();
            // to encorce the root Element is always present:
            // o.Property(p => p.Element).IsRequired();
        });
    }
}
