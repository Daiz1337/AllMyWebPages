using System.ComponentModel.DataAnnotations;

namespace Akribis.Models;

public class User
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите имя")]
    [StringLength(200)]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Введите e-mail")]
    [EmailAddress(ErrorMessage = "Некорректный e-mail")]
    [StringLength(150)]
    public string Email { get; set; } = "";

    public string PasswordHash { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}