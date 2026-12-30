using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Akribis.Data;
using Akribis.Models;

namespace Akribis.Pages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db) => _db = db;

    public List<Service> PopularServices { get; private set; } = new();
    public List<News> LatestNews { get; private set; } = new();

    public async Task OnGetAsync()
    {
        PopularServices = await _db.Services
            .Where(s => s.IsPopular)
            .Take(4)
            .ToListAsync();

        LatestNews = await _db.News
            .OrderByDescending(n => n.PublishedAt)
            .Take(3)
            .ToListAsync();
    }
}