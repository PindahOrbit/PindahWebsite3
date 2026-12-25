using System.ComponentModel.DataAnnotations;

namespace PindahWebsite3.Models;

public class SystemPopupSaveModel
{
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
    public string? Theme { get; set; }

    /// <summary>Harare time (CAT, UTC+2).</summary>
    [Required]
    public DateTime? StartsAtLocal { get; set; }

    /// <summary>Harare time (CAT, UTC+2). The pop-up stops showing at this moment.</summary>
    [Required]
    public DateTime? EndsAtLocal { get; set; }

    public bool IsEnabled { get; set; }
}
