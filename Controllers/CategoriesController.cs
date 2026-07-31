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
[Route("api/[controller]")]
[Authorize]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public CategoriesController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    private int GetCurrentUserId()
        => int.Parse(User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value);

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> GetCategories()
    {
        var userId = GetCurrentUserId();
        var categories = await _context.Categories
            .Where(c => c.UserId == userId)
            .ToListAsync();

        return Ok(_mapper.Map<IEnumerable<CategoryDto>>(categories));
    }

    [HttpPost]
    public async Task<ActionResult<CategoryDto>> CreateCategory(CreateCategoryDto dto)
    {
        var category = _mapper.Map<Category>(dto);
        category.UserId = GetCurrentUserId();

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        return Ok(_mapper.Map<CategoryDto>(category));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null || category.UserId != GetCurrentUserId())
            return NotFound();

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}