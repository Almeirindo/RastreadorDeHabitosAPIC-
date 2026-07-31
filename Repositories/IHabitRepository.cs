using HabitTracker.Api.Models;
using HabitTracker.Api.Repositories;

namespace HabitTracker.Api.Repositories;
public interface IHabitRepository
{
    Task<IEnumerable<Habit>> GetAllAsync();
    Task<Habit?> GetByIdAsync(int id);
    Task<Habit> CreateAsync(Habit habit);
    Task<bool> UpdateAsync(Habit habit);
    Task<bool> DeleteAsync(int id);
     Task<bool> ExistsAsync(int id);
     Task<IEnumerable<Habit>> GetAllByUserIdAsync(int userId);
}