using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Akribis.Data;
using Akribis.Models;

namespace Akribis.Pages;

public class DoctorsModel : PageModel
{
    private readonly AppDbContext _db;
    public DoctorsModel(AppDbContext db) => _db = db;

    public List<Doctor> Items { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Items = await _db.Doctors
            .OrderBy(d => d.Specialty)
            .ThenBy(d => d.FullName)
            .ToListAsync();
    }
}