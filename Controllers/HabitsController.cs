using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using HabitTracker.Api.DTOs;
using HabitTracker.Api.Models;
using HabitTracker.Api.Repositories;


namespace HabitTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HabitsController : ControllerBase
{
    private readonly IHabitRepository _repository;
    private readonly IMapper _mapper;

    public HabitsController(IHabitRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    // GET: api/habits
    [HttpGet]
    public async Task<ActionResult<IEnumerable<HabitDto>>> GetHabits()
    {
        var habits = await _repository.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<HabitDto>>(habits));
    }

    // GET: api/habits/5
    [HttpGet("{id}")]
    public async Task<ActionResult<HabitDto>> GetHabit(int id)
    {
        var habit = await _repository.GetByIdAsync(id);

        if (habit == null)
            return NotFound();

        return Ok(_mapper.Map<HabitDto>(habit));
    }

    // POST: api/habits
    [HttpPost]
    public async Task<ActionResult<HabitDto>> CreateHabit(CreateHabitDto dto)
    {
        var habit = _mapper.Map<Habit>(dto);
        habit.CreatedAt = DateTime.UtcNow;
        habit.IsActive = true;

        var created = await _repository.CreateAsync(habit);

        return CreatedAtAction(nameof(GetHabit), new { id = created.Id }, _mapper.Map<HabitDto>(created));
    }

    // PUT: api/habits/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateHabit(int id, UpdateHabitDto dto)
    {
        var habit = await _repository.GetByIdAsync(id);
        if (habit == null)
            return NotFound();

        _mapper.Map(dto, habit); // mapeia por cima do objeto existente, preservando Id e CreatedAt

        var success = await _repository.UpdateAsync(habit);
        if (!success)
            return NotFound();

        return NoContent();
    }

    // DELETE: api/habits/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteHabit(int id)
    {
        var success = await _repository.DeleteAsync(id);
        if (!success)
            return NotFound();

        return NoContent();
    }
}