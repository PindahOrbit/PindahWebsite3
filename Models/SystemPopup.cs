using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;

namespace PindahWebsite3.Models;

/// <summary>
/// A pop-up notice for one system. It shows between StartsAt and EndsAt (UTC, end exclusive) while enabled,
/// until the visitor dismisses it in their browser.
/// </summary>
public class SystemPopup
{
    /// <summary>System keys the clients ask for, with their CMS labels.</summary>
    public static readonly IReadOnlyDictionary<string, string> Systems = new Dictionary<string, string>
    {
        ["website"] = "Website (pindah.org)",
        ["basa"] = "Basa (ERP app)"
    };

    /// <summary>Looks a pop-up can use. Empty is the plain notice.</summary>
    public static readonly IReadOnlyDictionary<string, string> Themes = new Dictionary<string, string>
    {
        [""] = "Plain",
        ["christmas"] = "Christmas"
    };

    public static Expression<Func<SystemPopup, bool>> LiveFor(string system, DateTime utcNow) =>
        p => p.System == system && p.IsEnabled && p.StartsAt <= utcNow && p.EndsAt > utcNow;

    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string System { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Message { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Theme { get; set; } = string.Empty;

    public DateTime StartsAt { get; set; }

    public DateTime EndsAt { get; set; }

    public bool IsEnabled { get; set; } = true;

    public DateTime DateAdded { get; set; } = DateTime.UtcNow;
}
