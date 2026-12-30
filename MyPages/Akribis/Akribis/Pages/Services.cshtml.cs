using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Akribis.Data;
using Akribis.Models;

namespace Akribis.Pages;

public class ServicesModel : PageModel
{
    private readonly AppDbContext _db;
    public ServicesModel(AppDbContext db) => _db = db;

    public List<Service> Items { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Items = await _db.Services
            .OrderBy(s => s.Name)
            .ToListAsync();
    }
}