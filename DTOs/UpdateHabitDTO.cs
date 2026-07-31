namespace HabitTracker.Api.DTOs;

public class UpdateHabitDto
{
    public string Name {get; set;} = string.Empty;
    public string? Description {get; set; }
    public bool IsActive {get; set;}
    public int? CategoryId { get; set; }
}