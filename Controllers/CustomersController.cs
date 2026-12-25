using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PindahWebsite3.Data;

namespace PindahWebsite3.Controllers;

public class CustomersController : Controller
{
    private readonly PindahWebsite3Context _context;

    public CustomersController(PindahWebsite3Context context)
    {
        _context = context;
    }

    [HttpGet("customers")]
    public async Task<IActionResult> Index()
    {
        var customers = await _context.CustomerStories.AsNoTracking()
            .Where(c => c.IsPublished)
            .OrderBy(c => c.SortOrder).ThenBy(c => c.Name)
            .ToListAsync();
        return View(customers);
    }

    [HttpGet("customers/details/{slug}")]
    public async Task<IActionResult> Details(string slug)
    {
        var customer = await _context.CustomerStories.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Slug == slug && c.IsPublished);
        return customer == null ? NotFound() : View(customer);
    }
}
