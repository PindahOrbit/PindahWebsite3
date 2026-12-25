using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PindahWebsite3.Data;
using PindahWebsite3.Models;

namespace PindahWebsite3.Controllers;

[ApiController]
[Route("api/popups")]
public class PopupsController : ControllerBase
{
    private readonly PindahWebsite3Context _context;

    public PopupsController(PindahWebsite3Context context)
    {
        _context = context;
    }

    /// <summary>Pop-ups that are live right now for one system. Public and read-only, so any origin may read it.</summary>
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Active([FromQuery] string system)
    {
        Response.Headers.AccessControlAllowOrigin = "*";

        var popups = await _context.SystemPopups
            .AsNoTracking()
            .Where(SystemPopup.LiveFor(system, DateTime.UtcNow))
            .OrderBy(p => p.StartsAt)
            .ThenBy(p => p.Id)
            .Select(p => new { p.Id, p.Title, p.Message, p.Theme })
            .ToListAsync();
        return Ok(popups);
    }
}
