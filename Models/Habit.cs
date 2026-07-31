namespace HabitTracker.Api.Models;

public class Habit
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    public int UserId { get; set; }
    public User? User { get; set; }

    public int? CategoryId { get; set; } // nullable: hábito pode não ter categoria
    public Category? Category { get; set; }

    public ICollection<HabitLog> Logs { get; set; } = new List<HabitLog>();
}