using Microsoft.EntityFrameworkCore;
using HabitTracker.Api.Models;

namespace HabitTracker.Api.Data;

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Habit> Habits => Set<Habit>();
         public DbSet<User> Users => Set<User>();
         public DbSet<Category> Categories => Set<Category>();
         public DbSet<HabitLog> HabitLogs => Set<HabitLog>();
         protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
        modelBuilder.Entity<User>()
        .ToTable("Users")
        .HasIndex(u => u.Email)
        .IsUnique();
        modelBuilder.Entity<Habit>()
        .HasOne(h => h.Category)
        .WithMany(c => c.Habits)
        .HasForeignKey(h => h.CategoryId)
        .OnDelete(DeleteBehavior.SetNull);
        modelBuilder.Entity<HabitLog>()
        .HasIndex(hl => new { hl.HabitId, hl.Date })
        .IsUnique();
        modelBuilder.Entity<HabitLog>()
        .HasOne(hl => hl.Habit)
        .WithMany(h => h.Logs)
        .HasForeignKey(hl => hl.HabitId)
        .OnDelete(DeleteBehavior.Cascade);
        }
        
    }
   


