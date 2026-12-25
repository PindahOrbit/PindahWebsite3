using System.ComponentModel.DataAnnotations;

namespace PindahWebsite3.Models;

/// <summary>
/// A client shown on the landing-page logo strip and (when it has a story) on its own page.
/// Lives in the shared Supabase database: pindah.org shows every published story, basarx.com
/// reads only the ones flagged <see cref="IsHealth"/>.
/// </summary>
public class CustomerStory
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Slug { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Category { get; set; } = CustomerStoryCategories.Other;

    /// <summary>Health clients are the ones basarx.com is allowed to show.</summary>
    public bool IsHealth { get; set; }

    [MaxLength(300)]
    public string Locations { get; set; } = string.Empty;

    [MaxLength(500)]
    public string LogoUrl { get; set; } = string.Empty;

    [MaxLength(500)]
    public string WebsiteUrl { get; set; } = string.Empty;

    /// <summary>Pindah products or modules the client uses, comma separated.</summary>
    [MaxLength(300)]
    public string ModulesUsed { get; set; } = string.Empty;

    [MaxLength(400)]
    public string Summary { get; set; } = string.Empty;

    /// <summary>What Pindah did for the client. Plain paragraphs separated by blank lines.</summary>
    public string Story { get; set; } = string.Empty;

    public bool IsPublished { get; set; }

    public int SortOrder { get; set; }

    public DateTime DateAdded { get; set; } = DateTime.UtcNow;
}

public static class CustomerStoryCategories
{
    public const string Pharmacy = "Pharmacy";
    public const string Wholesale = "Wholesale & distribution";
    public const string Clinic = "Clinic & hospital";
    public const string Logistics = "Logistics";
    public const string HealthLogistics = "Health logistics";
    public const string Education = "Education";
    public const string Insurance = "Insurance";
    public const string Automotive = "Automotive";
    public const string Other = "Other";

    public static readonly string[] All = { Pharmacy, Wholesale, Clinic, Logistics, HealthLogistics, Education, Insurance, Automotive, Other };
}
