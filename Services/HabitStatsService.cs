using Microsoft.EntityFrameworkCore;
using HabitTracker.Api.Data;
using HabitTracker.Api.DTOs;

namespace HabitTracker.Api.Services;

public class HabitStatsService : IHabitStatsService
{
    private readonly AppDbContext _context;

    public HabitStatsService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<HabitStatsDto?> GetStatsAsync(int habitId, int userId)
    {
        var habit = await _context.Habits
            .FirstOrDefaultAsync(h => h.Id == habitId && h.UserId == userId);

        if (habit == null)
            return null;

        // Traz as datas concluídas, já ordenadas — base para todos os cálculos abaixo
        var completedDates = await _context.HabitLogs
            .Where(l => l.HabitId == habitId && l.Completed)
            .OrderBy(l => l.Date)
            .Select(l => l.Date)
            .ToListAsync();

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        return new HabitStatsDto
        {
            HabitId = habit.Id,
            HabitName = habit.Name,
            CurrentStreak = CalculateCurrentStreak(completedDates, today),
            LongestStreak = CalculateLongestStreak(completedDates),
            TotalCompletions = completedDates.Count,
            CompletionRateLast30Days = CalculateCompletionRate(completedDates, today, days: 30)
        };
    }

    // Streak atual: conta dias seguidos concluídos, terminando hoje ou ontem
    // (ontem porque a pessoa pode ainda não ter marcado o dia de hoje)
    private static int CalculateCurrentStreak(List<DateOnly> completedDates, DateOnly today)
    {
        var dateSet = completedDates.ToHashSet();

        var cursor = dateSet.Contains(today) ? today : today.AddDays(-1);

        if (!dateSet.Contains(cursor))
            return 0;

        var streak = 0;
        while (dateSet.Contains(cursor))
        {
            streak++;
            cursor = cursor.AddDays(-1);
        }

        return streak;
    }

    // Streak mais longo: percorre a lista ordenada procurando a maior sequência de dias consecutivos
    private static int CalculateLongestStreak(List<DateOnly> completedDates)
    {
        if (completedDates.Count == 0)
            return 0;

        var longest = 1;
        var current = 1;

        for (int i = 1; i < completedDates.Count; i++)
        {
            var gap = completedDates[i].DayNumber - completedDates[i - 1].DayNumber;

            if (gap == 1)
            {
                current++;
                longest = Math.Max(longest, current);
            }
            else if (gap > 1)
            {
                current = 1; // quebrou a sequência, reinicia contagem
            }
            // gap == 0 não deveria acontecer (constraint única no banco garante isso)
        }

        return longest;
    }

    // Taxa de conclusão: quantos dos últimos N dias tiveram registro de conclusão
    private static double CalculateCompletionRate(List<DateOnly> completedDates, DateOnly today, int days)
    {
        var windowStart = today.AddDays(-(days - 1));
        var dateSet = completedDates.ToHashSet();

        var completedInWindow = Enumerable.Range(0, days)
            .Select(offset => windowStart.AddDays(offset))
            .Count(date => dateSet.Contains(date));

        return Math.Round((double)completedInWindow / days * 100, 1);
    }
}