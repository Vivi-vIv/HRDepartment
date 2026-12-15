using HRDepartment.Api.Data;
using HRDepartment.Api.DTOs;
using HRDepartment.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRDepartment.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PositionsController : ControllerBase
{
    private const string AdminRole = "Администратор";
    private readonly AppDbContext _db;

    public PositionsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PositionDto>>> GetAll()
    {
        var list = await _db.Positions.AsNoTracking().OrderBy(p => p.Title)
            .Select(p => new PositionDto
            {
                PositionId = p.PositionId, Title = p.Title, Salary = p.Salary, Requirements = p.Requirements
            }).ToListAsync();
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var p = await _db.Positions.AsNoTracking().FirstOrDefaultAsync(x => x.PositionId == id);
        if (p == null) return NotFound(new { error = "Должность не найдена" });
        return Ok(new PositionDto
        {
            PositionId = p.PositionId, Title = p.Title, Salary = p.Salary, Requirements = p.Requirements
        });
    }

    [HttpPost]
    [Authorize(Roles = AdminRole)]
    public async Task<IActionResult> Create([FromBody] PositionDto dto)
    {
        var error = Validate(dto);
        if (error != null) return BadRequest(new { error });
        var title = dto.Title.Trim();
        if (await _db.Positions.AnyAsync(p => p.Title == title))
            return Conflict(new { error = "Должность с таким названием уже существует" });

        var position = new Position
        {
            Title = title,
            Salary = dto.Salary,
            Requirements = string.IsNullOrWhiteSpace(dto.Requirements) ? null : dto.Requirements.Trim()
        };
        _db.Positions.Add(position);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = position.PositionId }, new { positionId = position.PositionId });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = AdminRole)]
    public async Task<IActionResult> Update(int id, [FromBody] PositionDto dto)
    {
        var position = await _db.Positions.FindAsync(id);
        if (position == null) return NotFound(new { error = "Должность не найдена" });
        var error = Validate(dto);
        if (error != null) return BadRequest(new { error });
        var title = dto.Title.Trim();
        if (await _db.Positions.AnyAsync(p => p.Title == title && p.PositionId != id))
            return Conflict(new { error = "Должность с таким названием уже существует" });

        position.Title = title;
        position.Salary = dto.Salary;
        position.Requirements = string.IsNullOrWhiteSpace(dto.Requirements) ? null : dto.Requirements.Trim();
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = AdminRole)]
    public async Task<IActionResult> Delete(int id)
    {
        var position = await _db.Positions.FindAsync(id);
        if (position == null) return NotFound(new { error = "Должность не найдена" });
        if (await _db.StaffMovements.AnyAsync(m => m.PositionId == id))
            return Conflict(new { error = "По должности есть кадровые события, удалить её нельзя" });
        _db.Positions.Remove(position);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static string? Validate(PositionDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title)) return "Укажите название должности";
        if (dto.Salary <= 0) return "Оклад должен быть больше нуля";
        return null;
    }
}
