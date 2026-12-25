using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PindahWebsite3.Data;
using PindahWebsite3.Models;

namespace PindahWebsite3.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = CmsConstants.RoleAdmin)]
public class PopupsController : Controller
{
    private readonly PindahWebsite3Context _context;

    public PopupsController(PindahWebsite3Context context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var popups = await _context.SystemPopups
            .AsNoTracking()
            .OrderByDescending(p => p.EndsAt)
            .ThenByDescending(p => p.Id)
            .ToListAsync();
        return View(popups);
    }

    /// <summary>Times are entered in Harare time (CAT, UTC+2, no daylight saving) and stored as UTC.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SystemPopupSaveModel model)
    {
        if (!ModelState.IsValid || !SystemPopup.Systems.ContainsKey(model.System)
            || !SystemPopup.Themes.ContainsKey(model.Theme ?? string.Empty))
        {
            TempData["Error"] = "Could not add pop-up. Check the form and try again.";
            return RedirectToAction(nameof(Index));
        }

        if (model.EndsAtLocal <= model.StartsAtLocal)
        {
            TempData["Error"] = "The end must be after the start.";
            return RedirectToAction(nameof(Index));
        }

        _context.SystemPopups.Add(new SystemPopup
        {
            System = model.System,
            Title = model.Title.Trim(),
            Message = model.Message.Trim(),
            Theme = model.Theme ?? string.Empty,
            StartsAt = model.StartsAtLocal!.Value.AddHours(-2),
            EndsAt = model.EndsAtLocal!.Value.AddHours(-2),
            IsEnabled = model.IsEnabled,
            DateAdded = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();
        TempData["Success"] = "Pop-up added.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetEnabled(int id, bool enabled)
    {
        var popup = await _context.SystemPopups.FindAsync(id);
        if (popup == null)
        {
            TempData["Error"] = "Pop-up not found.";
            return RedirectToAction(nameof(Index));
        }

        popup.IsEnabled = enabled;
        await _context.SaveChangesAsync();
        TempData["Success"] = $"\"{popup.Title}\" turned {(enabled ? "on" : "off")}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var popup = await _context.SystemPopups.FindAsync(id);
        if (popup == null)
        {
            TempData["Error"] = "Pop-up not found.";
            return RedirectToAction(nameof(Index));
        }

        _context.SystemPopups.Remove(popup);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Removed \"{popup.Title}\".";
        return RedirectToAction(nameof(Index));
    }
}
