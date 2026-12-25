using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PindahWebsite3.Data;
using PindahWebsite3.Models;
using PindahWebsite3.Services;

namespace PindahWebsite3.Controllers;

public class HomeController : Controller
{
    private readonly FeaturedNewsService _featuredNews;

    private readonly PindahWebsite3Context _context;
    private readonly ILogger<HomeController> _logger;

    public HomeController(FeaturedNewsService featuredNews, PindahWebsite3Context context, ILogger<HomeController> logger)
    {
        _featuredNews = featuredNews;
        _context = context;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HomeIndexViewModel
        {
            FeaturedNews = await _featuredNews.GetLandingFeaturedAsync(),
            Modules = GetModuleCards(),
            Customers = await LoadCustomersAsync(),
            IsChristmas = await IsChristmasAsync()
        };

        return View(model);
    }

    private async Task<List<CustomerStory>> LoadCustomersAsync()
    {
        try
        {
            return await _context.CustomerStories.AsNoTracking()
                .Where(c => c.IsPublished)
                .OrderBy(c => c.SortOrder).ThenBy(c => c.Name)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            // The logo strip is decoration: never take the landing page down with it.
            _logger.LogWarning(ex, "Could not load customer stories for the landing page.");
            return new List<CustomerStory>();
        }
    }

    /// <summary>The Christmas landing page follows the website's Christmas pop-up, so both end together.</summary>
    private async Task<bool> IsChristmasAsync()
    {
        try
        {
            return await _context.SystemPopups.AsNoTracking()
                .Where(SystemPopup.LiveFor("website", DateTime.UtcNow))
                .AnyAsync(p => p.Theme == "christmas");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not check the Christmas theme for the landing page.");
            return false;
        }
    }

    private static List<ModuleCardViewModel> GetModuleCards() =>
    [
        new ModuleCardViewModel
        {
            IconClass = "bi-diagram-3",
            ImageUrl = "/images/heroes/hero-erp.jpg",
            Title = "Enterprise Resource Planning",
            Description = "Centralized finance, procurement, inventory, sales, and project management. Native multi-currency support for Zimbabwe's USD/ZiG environment with IFRS compliance at transaction level.",
            LinkText = "ERP solutions",
            Controller = "Erp"
        },
        new ModuleCardViewModel
        {
            IconClass = "bi-calculator",
            ImageUrl = "/images/heroes/hero-accounting.jpg",
            Title = "Accounting & Financial Management",
            Description = "General ledger, accounts payable, accounts receivable, fixed assets, and tax management. Automated ZIMRA fiscal device integration and statutory reporting.",
            LinkText = "Accounting solutions",
            Controller = "Accounting"
        },
        new ModuleCardViewModel
        {
            IconClass = "bi-people",
            ImageUrl = "/images/heroes/hero-crm.jpg",
            Title = "Customer Relationship Management",
            Description = "Complete sales pipeline, lead tracking, quotation management, and service desk. Unified customer history across every touchpoint.",
            LinkText = "CRM solutions",
            Controller = "Crm"
        },
        new ModuleCardViewModel
        {
            IconClass = "bi-hospital",
            ImageUrl = "/images/heroes/hero-hospital.jpg",
            Title = "Hospital & Healthcare Management",
            Description = "Patient registration, clinical records, outpatient and inpatient workflows, pharmacy, laboratory, and healthcare billing integrated end-to-end.",
            LinkText = "Healthcare solutions",
            Controller = "Hospital"
        },
        new ModuleCardViewModel
        {
            IconClass = "bi-capsule",
            ImageUrl = "/images/heroes/hero-hospital.jpg",
            Title = "BasaRx — Pharmacy, EHR & Healthcare ERP",
            Description = "Dispensing, pharmacist verification, FEFO stock, refills, medical aid claims, and full electronic health records on one ERP — clinic, counter, and ledger together.",
            LinkText = "Open BasaRx",
            Href = "https://basarx.com",
            LinkRel = "noopener"
        },
        new ModuleCardViewModel
        {
            IconClass = "bi-mortarboard",
            ImageUrl = "/images/heroes/hero-education.jpg",
            Title = "School Management System",
            Description = "Student enrollment, academic records, attendance, fee billing, timetabling, and parent communication. Complete student lifecycle administration.",
            LinkText = "Education solutions",
            Controller = "Sms"
        },
        new ModuleCardViewModel
        {
            IconClass = "bi-book",
            ImageUrl = "/images/modules/sector-education.png",
            Title = "Pindah Course",
            Description = "Free Heritage-Based Curriculum lessons for Zimbabwe primary schools — grade courses, stories, practice, and teacher-guide PDFs. A Pindah.org product beside Frame and Basa.",
            LinkText = "Open Pindah Course",
            Href = "https://courses.edtech.co.zw"
        },
        new ModuleCardViewModel
        {
            IconClass = "bi-gear-wide-connected",
            ImageUrl = "/images/heroes/hero-manufacturing.jpg",
            Title = "Manufacturing & Production",
            Description = "Bill of materials, production scheduling, shop floor control, quality management, costing, and maintenance. ISO-aligned manufacturing execution.",
            LinkText = "Manufacturing solutions",
            Controller = "Manufacturing"
        },
        new ModuleCardViewModel
        {
            IconClass = "bi-truck",
            ImageUrl = "/images/heroes/hero-logistics.jpg",
            Title = "Logistics & Fleet Management",
            Description = "Route optimization, vehicle tracking, driver management, cross-border documentation, and delivery analytics for transport operators.",
            LinkText = "Logistics solutions",
            Controller = "Logistics"
        },
        new ModuleCardViewModel
        {
            IconClass = "bi-shield-plus",
            ImageUrl = "/images/heroes/hero-insurance.jpg",
            Title = "Insurance & Broker Management",
            Description = "Policy administration, underwriting, claims processing, premium collection, and broker management for insurance operations.",
            LinkText = "Insurance solutions",
            Controller = "Insurance"
        },
        new ModuleCardViewModel
        {
            IconClass = "bi-bricks",
            ImageUrl = "/images/heroes/hero-construction.jpg",
            Title = "Construction & Project Control",
            Description = "Project planning, cost control, progress billing, site management, and subcontractor coordination for construction firms.",
            LinkText = "Construction solutions",
            Controller = "Construction"
        }
    ];

    [Route("/privacy")]
    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
