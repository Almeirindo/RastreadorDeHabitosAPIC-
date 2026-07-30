using Microsoft.EntityFrameworkCore;
using HabitTracker.Api.Models;

namespace HabitTracker.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Habit> Habits => Set<Habit>();
    }
}

