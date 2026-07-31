using Microsoft.EntityFrameworkCore;
using HabitTracker.Api.Data;
using HabitTracker.Api.Models;

namespace HabitTracker.Api.Repositories;

public class HabitRepository : IHabitRepository
{
    private readonly AppDbContext _context;

    public HabitRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Habit>> GetAllAsync()
        => await _context.Habits
            .Include(h => h.Category)
            .ToListAsync();

    public async Task<IEnumerable<Habit>> GetAllByUserIdAsync(int userId)
        => await _context.Habits
            .Include(h => h.Category)
            .Where(h => h.UserId == userId)
            .ToListAsync();

    public async Task<Habit?> GetByIdAsync(int id)
        => await _context.Habits
            .Include(h => h.Category)
            .FirstOrDefaultAsync(h => h.Id == id);

    public async Task<Habit> CreateAsync(Habit habit)
    {
        _context.Habits.Add(habit);
        await _context.SaveChangesAsync();
        return habit;
    }

    public async Task<bool> UpdateAsync(Habit habit)
    {
        _context.Entry(habit).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await ExistsAsync(habit.Id))
                return false;
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var habit = await _context.Habits.FindAsync(id);
        if (habit == null)
            return false;

        _context.Habits.Remove(habit);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
        => await _context.Habits.AnyAsync(h => h.Id == id);
}