using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Akribis.Data;
using Akribis.Models;

namespace Akribis.Pages;

public class NewsModel : PageModel
{
    private readonly AppDbContext _db;
    public NewsModel(AppDbContext db) => _db = db;

    public List<Akribis.Models.News> Items { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Items = await _db.News
            .OrderByDescending(n => n.PublishedAt)
            .ToListAsync();
    }
}