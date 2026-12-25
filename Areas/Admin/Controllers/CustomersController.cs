using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PindahWebsite3.Data;
using PindahWebsite3.Models;

namespace PindahWebsite3.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = CmsConstants.RoleAdmin)]
public class CustomersController : Controller
{
    private readonly PindahWebsite3Context _context;

    public CustomersController(PindahWebsite3Context context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var customers = await _context.CustomerStories
            .AsNoTracking()
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Name)
            .ToListAsync();
        return View(customers);
    }

    public IActionResult Create() => View("Edit", new CustomerStory { IsPublished = true });

    public async Task<IActionResult> Edit(int id)
    {
        var customer = await _context.CustomerStories.FindAsync(id);
        return customer == null ? NotFound() : View(customer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(
        [Bind("Id,Name,Slug,Category,IsHealth,Locations,LogoUrl,WebsiteUrl,ModulesUsed,Summary,Story,IsPublished,SortOrder")] CustomerStory model)
    {
        model.Name = (model.Name ?? string.Empty).Trim();
        model.Slug = Slugify(string.IsNullOrWhiteSpace(model.Slug) ? model.Name : model.Slug);
        model.Category = string.IsNullOrWhiteSpace(model.Category) ? CustomerStoryCategories.Other : model.Category.Trim();
        model.Locations = (model.Locations ?? string.Empty).Trim();
        model.LogoUrl = (model.LogoUrl ?? string.Empty).Trim();
        model.WebsiteUrl = (model.WebsiteUrl ?? string.Empty).Trim();
        model.ModulesUsed = (model.ModulesUsed ?? string.Empty).Trim();
        model.Summary = (model.Summary ?? string.Empty).Trim();
        model.Story = (model.Story ?? string.Empty).Trim();

        if (!ModelState.IsValid || model.Slug.Length == 0)
        {
            ModelState.AddModelError(string.Empty, "Name is required and the slug must contain letters or numbers.");
            return View("Edit", model);
        }

        if (!IsHttpUrlOrEmpty(model.LogoUrl) && !model.LogoUrl.StartsWith('/'))
        {
            ModelState.AddModelError(nameof(model.LogoUrl), "Logo must be an https:// URL or a /path on this site.");
            return View("Edit", model);
        }

        if (!IsHttpUrlOrEmpty(model.WebsiteUrl))
        {
            ModelState.AddModelError(nameof(model.WebsiteUrl), "Website must be an https:// URL.");
            return View("Edit", model);
        }

        if (await _context.CustomerStories.AnyAsync(c => c.Slug == model.Slug && c.Id != model.Id))
        {
            ModelState.AddModelError(nameof(model.Slug), "Another customer already uses this slug.");
            return View("Edit", model);
        }

        if (model.Id == 0)
        {
            model.DateAdded = DateTime.UtcNow;
            _context.CustomerStories.Add(model);
        }
        else
        {
            var existing = await _context.CustomerStories.FindAsync(model.Id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.Name = model.Name;
            existing.Slug = model.Slug;
            existing.Category = model.Category;
            existing.IsHealth = model.IsHealth;
            existing.Locations = model.Locations;
            existing.LogoUrl = model.LogoUrl;
            existing.WebsiteUrl = model.WebsiteUrl;
            existing.ModulesUsed = model.ModulesUsed;
            existing.Summary = model.Summary;
            existing.Story = model.Story;
            existing.IsPublished = model.IsPublished;
            existing.SortOrder = model.SortOrder;
        }

        await _context.SaveChangesAsync();
        TempData["Success"] = $"Saved \"{model.Name}\".";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var customer = await _context.CustomerStories.FindAsync(id);
        if (customer == null)
        {
            TempData["Error"] = "Customer not found.";
            return RedirectToAction(nameof(Index));
        }

        _context.CustomerStories.Remove(customer);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Removed \"{customer.Name}\".";
        return RedirectToAction(nameof(Index));
    }

    private static bool IsHttpUrlOrEmpty(string value) =>
        value.Length == 0 ||
        (Uri.TryCreate(value, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp));

    private static string Slugify(string value) =>
        Regex.Replace(value.Trim().ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
}
