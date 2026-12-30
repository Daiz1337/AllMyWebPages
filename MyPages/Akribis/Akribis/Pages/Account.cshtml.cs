using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Akribis.Data;
using Akribis.Models;

namespace Akribis.Pages;

[Authorize]
public class AccountModel : PageModel
{
    private readonly AppDbContext _db;
    public AccountModel(AppDbContext db) => _db = db;

    public User? CurrentUser { get; private set; }
    public List<Appointment> Appointments { get; private set; } = new();

    public async Task OnGetAsync()
    {
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idStr, out var userId)) return;

        CurrentUser = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);

        if (CurrentUser != null)
        {
            Appointments = await _db.Appointments
                .Where(a => a.PatientName == CurrentUser.FullName)
                .OrderByDescending(a => a.AppointmentAt)
                .Take(10)
                .ToListAsync();
        }
    }
}