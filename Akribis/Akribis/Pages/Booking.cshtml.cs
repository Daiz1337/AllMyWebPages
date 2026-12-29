using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Akribis.Data;
using Akribis.Models;

namespace Akribis.Pages;

public class BookingModel : PageModel
{
    private readonly AppDbContext _db;
    public BookingModel(AppDbContext db) => _db = db;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public List<Service> Services { get; private set; } = new();
    public List<Doctor> Doctors { get; private set; } = new();
    public string? SuccessMessage { get; set; }

    public class InputModel
    {
        [Required(ErrorMessage = "Введите имя")]
        [StringLength(200)]
        public string PatientName { get; set; } = "";

        [Required(ErrorMessage = "Введите телефон")]
        [Phone(ErrorMessage = "Некорректный телефон")]
        public string Phone { get; set; } = "";

        public int? ServiceId { get; set; }
        public int? DoctorId { get; set; }

        [Required(ErrorMessage = "Выберите дату и время")]
        public DateTime AppointmentAt { get; set; }
    }

    public async Task OnGetAsync(int? serviceId, int? doctorId)
    {
        Services = await _db.Services.OrderBy(s => s.Name).ToListAsync();
        Doctors = await _db.Doctors.OrderBy(d => d.FullName).ToListAsync();

        if (serviceId.HasValue) Input.ServiceId = serviceId;
        if (doctorId.HasValue) Input.DoctorId = doctorId;

        Input.AppointmentAt = DateTime.Now.AddDays(1);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Services = await _db.Services.OrderBy(s => s.Name).ToListAsync();
        Doctors = await _db.Doctors.OrderBy(d => d.FullName).ToListAsync();

        if (!ModelState.IsValid) return Page();

        _db.Appointments.Add(new Appointment
        {
            PatientName = Input.PatientName.Trim(),
            Phone = Input.Phone.Trim(),
            ServiceId = Input.ServiceId,
            DoctorId = Input.DoctorId,
            AppointmentAt = Input.AppointmentAt,
            CreatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();

        SuccessMessage = "Заявка принята! Мы свяжемся с вами для подтверждения.";
        ModelState.Clear();
        Input = new InputModel { AppointmentAt = DateTime.Now.AddDays(1) };
        return Page();
    }
}