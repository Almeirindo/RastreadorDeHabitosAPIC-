namespace HabitTracker.Api.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = "#6366F1"; // cor hex, útil pro frontend depois

    public int UserId { get; set; }
    public User? User { get; set; }

    public ICollection<Habit> Habits { get; set; } = new List<Habit>();
}