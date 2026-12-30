namespace Akribis.Models;

public class Doctor
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Specialty { get; set; } = "";
    public int ExperienceYears { get; set; }
    public string? PhotoUrl { get; set; }
}