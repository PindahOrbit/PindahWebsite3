namespace PindahWebsite3.Models;

public class HomeIndexViewModel
{
    public List<ModuleCardViewModel> Modules { get; set; } = new();
    public List<News> FeaturedNews { get; set; } = new();
    public List<CustomerStory> Customers { get; set; } = new();

    /// <summary>True while a Christmas pop-up is live for the website.</summary>
    public bool IsChristmas { get; set; }
}
