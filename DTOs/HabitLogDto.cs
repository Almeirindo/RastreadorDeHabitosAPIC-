namespace HabitTracker.Api.DTOs;

public class HabitLogDto
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public bool Completed { get; set; }
}