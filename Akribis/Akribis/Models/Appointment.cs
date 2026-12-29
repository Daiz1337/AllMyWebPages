namespace Akribis.Models;

public class Appointment
{
    public int Id { get; set; }
    public string PatientName { get; set; } = "";
    public string Phone { get; set; } = "";
    public int? DoctorId { get; set; }
    public int? ServiceId { get; set; }
    public DateTime AppointmentAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}