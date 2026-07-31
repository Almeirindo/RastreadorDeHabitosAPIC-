using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using System.IdentityModel.Tokens.Jwt;
using HabitTracker.Api.Data;
using HabitTracker.Api.DTOs;
using HabitTracker.Api.Models;

namespace HabitTracker.Api.Controllers;

[ApiController]
[Route("api/habits/{habitId}/logs")]
[Authorize]
public class HabitLogsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public HabitLogsController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    private int GetCurrentUserId()
        => int.Parse(User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value);

    private async Task<Habit?> GetOwnedHabitAsync(int habitId)
    {
        var habit = await _context.Habits.FindAsync(habitId);
        if (habit == null || habit.UserId != GetCurrentUserId())
            return null;
        return habit;
    }

    // GET: api/habits/5/logs
    [HttpGet]
    public async Task<ActionResult<IEnumerable<HabitLogDto>>> GetLogs(int habitId)
    {
        var habit = await GetOwnedHabitAsync(habitId);
        if (habit == null)
            return NotFound();

        var logs = await _context.HabitLogs
            .Where(l => l.HabitId == habitId)
            .OrderByDescending(l => l.Date)
            .ToListAsync();

        return Ok(_mapper.Map<IEnumerable<HabitLogDto>>(logs));
    }

    // POST: api/habits/5/logs  (marcar como concluído em uma data)
    [HttpPost]
    public async Task<ActionResult<HabitLogDto>> CreateLog(int habitId, CreateHabitLogDto dto)
    {
        var habit = await GetOwnedHabitAsync(habitId);
        if (habit == null)
            return NotFound();

        var alreadyExists = await _context.HabitLogs
            .AnyAsync(l => l.HabitId == habitId && l.Date == dto.Date);

        if (alreadyExists)
            return Conflict(new { message = "Este hábito já foi registrado nesta data." });

        var log = new HabitLog
        {
            HabitId = habitId,
            Date = dto.Date,
            Completed = true
        };

        _context.HabitLogs.Add(log);
        await _context.SaveChangesAsync();

        return Ok(_mapper.Map<HabitLogDto>(log));
    }

    // DELETE: api/habits/5/logs/10  (desmarcar)
    [HttpDelete("{logId}")]
    public async Task<IActionResult> DeleteLog(int habitId, int logId)
    {
        var habit = await GetOwnedHabitAsync(habitId);
        if (habit == null)
            return NotFound();

        var log = await _context.HabitLogs.FirstOrDefaultAsync(l => l.Id == logId && l.HabitId == habitId);
        if (log == null)
            return NotFound();

        _context.HabitLogs.Remove(log);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}