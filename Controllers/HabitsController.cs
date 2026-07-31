using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AutoMapper;
using System.IdentityModel.Tokens.Jwt;
using HabitTracker.Api.DTOs;
using HabitTracker.Api.Models;
using HabitTracker.Api.Repositories;
using HabitTracker.Api.Services;

namespace HabitTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class HabitsController : ControllerBase
{
    private readonly IHabitRepository _repository;
    private readonly IMapper _mapper;
    private readonly IHabitStatsService _statsService;

    public HabitsController(IHabitRepository repository, IMapper mapper, IHabitStatsService statsService)
    {
        _repository = repository;
        _mapper = mapper;
        _statsService = statsService;
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        return int.Parse(userIdClaim!);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<HabitDto>>> GetHabits()
    {
        var userId = GetCurrentUserId();
        var habits = await _repository.GetAllByUserIdAsync(userId);
        return Ok(_mapper.Map<IEnumerable<HabitDto>>(habits));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<HabitDto>> GetHabit(int id)
    {
        var habit = await _repository.GetByIdAsync(id);
        if (habit == null || habit.UserId != GetCurrentUserId())
            return NotFound();

        return Ok(_mapper.Map<HabitDto>(habit));
    }

    [HttpPost]
    public async Task<ActionResult<HabitDto>> CreateHabit(CreateHabitDto dto)
    {
        var habit = _mapper.Map<Habit>(dto);
        habit.CreatedAt = DateTime.UtcNow;
        habit.IsActive = true;
        habit.UserId = GetCurrentUserId();

        var created = await _repository.CreateAsync(habit);

        return CreatedAtAction(nameof(GetHabit), new { id = created.Id }, _mapper.Map<HabitDto>(created));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateHabit(int id, UpdateHabitDto dto)
    {
        var habit = await _repository.GetByIdAsync(id);
        if (habit == null || habit.UserId != GetCurrentUserId())
            return NotFound();

        _mapper.Map(dto, habit);

        var success = await _repository.UpdateAsync(habit);
        if (!success)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteHabit(int id)
    {
        var habit = await _repository.GetByIdAsync(id);
        if (habit == null || habit.UserId != GetCurrentUserId())
            return NotFound();

        await _repository.DeleteAsync(id);
        return NoContent();
    }

    [HttpGet("{id}/stats")]
    public async Task<ActionResult<HabitStatsDto>> GetStats(int id)
    {
        var stats = await _statsService.GetStatsAsync(id, GetCurrentUserId());
        if (stats == null)
            return NotFound();

        return Ok(stats);
    }
}