using HabitTracker.Api.DTOs;

namespace HabitTracker.Api.Services;

public interface IHabitStatsService
{
    Task<HabitStatsDto?> GetStatsAsync(int habitId, int userId);
}