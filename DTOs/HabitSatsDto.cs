namespace HabitTracker.Api.DTOs;

public class HabitStatsDto
{
    public int HabitId { get; set; }
    public string HabitName { get; set; } = string.Empty;
    public int CurrentStreak { get; set; }
    public int LongestStreak { get; set; }
    public int TotalCompletions { get; set; }
    public double CompletionRateLast30Days { get; set; }
}