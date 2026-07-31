using System.ComponentModel.DataAnnotations.Schema;

namespace HabitTracker.Api.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [NotMapped]
    public int Age
    {
        get
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var age = today.Year - DateOfBirth.Year;

            // Ajusta se o aniversário ainda não aconteceu este ano
            if (DateOfBirth > today.AddYears(-age))
                age--;

            return age;
        }
    }
}