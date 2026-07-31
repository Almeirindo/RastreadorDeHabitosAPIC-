namespace HabitTracker.Api.DTOs;

public class CreateHabitDto
{
    public string Name {get; set;} = string.Empty;
    public string? Description {get; set;}
    public int? CategoryId { get; set; }
}