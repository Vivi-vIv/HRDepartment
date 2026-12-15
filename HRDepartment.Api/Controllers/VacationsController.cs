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
public class VacationsController : ControllerBase
{
    private const string HrRoles = "Администратор,Кадровик";
    private readonly AppDbContext _db;

    public VacationsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<VacationDto>>> GetAll(
        [FromQuery] int? employeeId,
        [FromQuery(Name = "from")] DateTime? fromDate, [FromQuery(Name = "to")] DateTime? toDate)
    {
        var q = _db.Vacations.AsNoTracking().AsQueryable();
        if (employeeId.HasValue) q = q.Where(v => v.EmployeeId == employeeId.Value);
        if (fromDate.HasValue)
        {
            var f = fromDate.Value.Date;
            q = q.Where(v => v.EndDate >= f);
        }
        if (toDate.HasValue)
        {
            var t = toDate.Value.Date;
            q = q.Where(v => v.StartDate <= t);
        }
        var list = await q.OrderByDescending(v => v.StartDate).Select(v => new VacationDto
        {
            VacationId = v.VacationId,
            EmployeeId = v.EmployeeId,
            EmployeeName = v.Employee!.FullName,
            VacationTypeId = v.VacationTypeId,
            TypeName = v.VacationType!.TypeName,
            StartDate = v.StartDate,
            EndDate = v.EndDate
        }).ToListAsync();
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var v = await _db.Vacations.AsNoTracking().Where(x => x.VacationId == id)
            .Select(x => new VacationDto
            {
                VacationId = x.VacationId,
                EmployeeId = x.EmployeeId,
                EmployeeName = x.Employee!.FullName,
                VacationTypeId = x.VacationTypeId,
                TypeName = x.VacationType!.TypeName,
                StartDate = x.StartDate,
                EndDate = x.EndDate
            }).FirstOrDefaultAsync();
        if (v == null) return NotFound(new { error = "Отпуск не найден" });
        return Ok(v);
    }

    [HttpPost]
    [Authorize(Roles = HrRoles)]
    public async Task<IActionResult> Create([FromBody] VacationCreateDto dto)
    {
        var start = dto.StartDate.Date;
        var end = dto.EndDate.Date;
        if (end < start)
            return BadRequest(new { error = "Дата окончания не может быть раньше даты начала" });

        var employee = await _db.Employees.FindAsync(dto.EmployeeId);
        if (employee == null) return NotFound(new { error = "Сотрудник не найден" });
        if (await _db.VacationTypes.FindAsync(dto.VacationTypeId) == null)
            return NotFound(new { error = "Тип отпуска не найден" });
        if (!employee.IsActive)
            return Conflict(new { error = "Сотрудник уволен, отпуск оформить нельзя" });

        var overlap = await _db.Vacations.AnyAsync(v =>
            v.EmployeeId == dto.EmployeeId && v.StartDate <= end && v.EndDate >= start);
        if (overlap)
            return Conflict(new { error = "Период пересекается с другим отпуском сотрудника" });

        var vacation = new Vacation
        {
            EmployeeId = dto.EmployeeId,
            VacationTypeId = dto.VacationTypeId,
            StartDate = start,
            EndDate = end
        };
        _db.Vacations.Add(vacation);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = vacation.VacationId }, new { vacationId = vacation.VacationId });
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = HrRoles)]
    public async Task<IActionResult> Delete(int id)
    {
        var vacation = await _db.Vacations.FindAsync(id);
        if (vacation == null) return NotFound(new { error = "Отпуск не найден" });
        _db.Vacations.Remove(vacation);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
