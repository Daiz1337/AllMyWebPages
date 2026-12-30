using Microsoft.EntityFrameworkCore;
using Akribis.Models;

namespace Akribis.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Service> Services => Set<Service>();
    public DbSet<News> News => Set<News>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Service>(e =>
        {
            e.ToTable("services");
            e.Property(s => s.Id).HasColumnName("id");
            e.Property(s => s.Name).HasColumnName("name");
            e.Property(s => s.Description).HasColumnName("description");
            e.Property(s => s.Price).HasColumnName("price");
            e.Property(s => s.IsPopular).HasColumnName("is_popular");
        });

        mb.Entity<News>(e =>
        {
            e.ToTable("news");
            e.Property(n => n.Id).HasColumnName("id");
            e.Property(n => n.Title).HasColumnName("title");
            e.Property(n => n.Body).HasColumnName("body");
            e.Property(n => n.PublishedAt).HasColumnName("published_at");
            e.Property(n => n.ImageUrl).HasColumnName("image_url");
        });

        mb.Entity<Doctor>(e =>
        {
            e.ToTable("doctors");
            e.Property(d => d.Id).HasColumnName("id");
            e.Property(d => d.FullName).HasColumnName("full_name");
            e.Property(d => d.Specialty).HasColumnName("specialty");
            e.Property(d => d.ExperienceYears).HasColumnName("experience_years");
            e.Property(d => d.PhotoUrl).HasColumnName("photo_url");
        });

        mb.Entity<Appointment>(e =>
        {
            e.ToTable("appointments");
            e.Property(a => a.Id).HasColumnName("id");
            e.Property(a => a.PatientName).HasColumnName("patient_name");
            e.Property(a => a.Phone).HasColumnName("phone");
            e.Property(a => a.DoctorId).HasColumnName("doctor_id");
            e.Property(a => a.ServiceId).HasColumnName("service_id");
            e.Property(a => a.AppointmentAt).HasColumnName("appointment_at");
            e.Property(a => a.CreatedAt).HasColumnName("created_at");
        });

        // --- пользователи ---
        mb.Entity<User>(e =>
        {
            e.ToTable("users");
            e.Property(u => u.Id).HasColumnName("id");
            e.Property(u => u.FullName).HasColumnName("full_name");
            e.Property(u => u.Email).HasColumnName("email");
            e.Property(u => u.PasswordHash).HasColumnName("password_hash");
            e.Property(u => u.CreatedAt).HasColumnName("created_at");
            e.HasIndex(u => u.Email).IsUnique();
        });
    }
}