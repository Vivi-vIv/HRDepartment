using HRDepartment.Api.Data;
using HRDepartment.Api.DTOs;
using HRDepartment.Api.Models;
using HRDepartment.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRDepartment.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private const string HrRoles = "Администратор,Кадровик";
    private readonly AppDbContext _db;

    public EmployeesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmployeeListDto>>> GetAll(
        [FromQuery] string? search, [FromQuery] int? positionId, [FromQuery] bool? active)
    {
        var q = _db.Employees.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            q = q.Where(e => e.FullName.Contains(s));
        }
        if (active.HasValue)
            q = q.Where(e => e.IsActive == active.Value);
        if (positionId.HasValue)
        {
            var pid = positionId.Value;
            q = q.Where(e => e.Movements
                .OrderByDescending(m => m.MovementDate).ThenByDescending(m => m.MovementId)
                .Select(m => m.PositionId).FirstOrDefault() == pid);
        }

        var list = await q.OrderBy(e => e.FullName).Select(e => new EmployeeListDto
        {
            EmployeeId = e.EmployeeId,
            FullName = e.FullName,
            BirthDate = e.BirthDate,
            Phone = e.Phone,
            Education = e.Education,
            IsActive = e.IsActive,
            PositionId = e.Movements
                .OrderByDescending(m => m.MovementDate).ThenByDescending(m => m.MovementId)
                .Select(m => (int?)m.PositionId).FirstOrDefault(),
            PositionTitle = e.Movements
                .OrderByDescending(m => m.MovementDate).ThenByDescending(m => m.MovementId)
                .Select(m => m.Position!.Title).FirstOrDefault()
        }).ToListAsync();
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var e = await _db.Employees.AsNoTracking().FirstOrDefaultAsync(x => x.EmployeeId == id);
        if (e == null) return NotFound(new { error = "Сотрудник не найден" });

        var movements = await _db.StaffMovements.AsNoTracking()
            .Where(m => m.EmployeeId == id)
            .OrderByDescending(m => m.MovementDate).ThenByDescending(m => m.MovementId)
            .Select(m => new MovementDto
            {
                MovementId = m.MovementId,
                MovementType = m.MovementType,
                MovementDate = m.MovementDate,
                PositionId = m.PositionId,
                PositionTitle = m.Position!.Title,
                Reason = m.Reason
            }).ToListAsync();

        var vacations = await _db.Vacations.AsNoTracking()
            .Where(v => v.EmployeeId == id)
            .OrderByDescending(v => v.StartDate)
            .Select(v => new VacationDto
            {
                VacationId = v.VacationId,
                EmployeeId = v.EmployeeId,
                EmployeeName = v.Employee!.FullName,
                VacationTypeId = v.VacationTypeId,
                TypeName = v.VacationType!.TypeName,
                StartDate = v.StartDate,
                EndDate = v.EndDate
            }).ToListAsync();

        var current = movements.FirstOrDefault();
        return Ok(new EmployeeDetailsDto
        {
            EmployeeId = e.EmployeeId,
            FullName = e.FullName,
            BirthDate = e.BirthDate,
            PassportNumber = e.PassportNumber,
            Address = e.Address,
            Phone = e.Phone,
            Education = e.Education,
            IsActive = e.IsActive,
            PositionId = current?.PositionId,
            PositionTitle = current?.PositionTitle,
            Movements = movements,
            Vacations = vacations
        });
    }

    [HttpPost("hire")]
    [Authorize(Roles = HrRoles)]
    public async Task<IActionResult> Hire([FromBody] HireDto dto)
    {
        if (!InputValidator.IsValidFullName(dto.FullName))
            return BadRequest(new { error = "ФИО должно состоять из букв, пробелов и дефисов (не менее двух слов)" });
        if (!InputValidator.IsAdult(dto.BirthDate))
            return BadRequest(new { error = "Сотрудник должен быть старше 18 лет" });
        if (!InputValidator.IsValidPassport(dto.PassportNumber))
            return BadRequest(new { error = "Паспорт должен состоять из 10 цифр" });
        var phone = InputValidator.NormalizePhone(dto.Phone);
        if (phone.Length != 12)
            return BadRequest(new { error = "Телефон должен состоять из кода +7 и 10 цифр" });
        if (string.IsNullOrWhiteSpace(dto.Address))
            return BadRequest(new { error = "Укажите адрес" });
        if (!InputValidator.IsValidEducation(dto.Education))
            return BadRequest(new { error = "Выберите образование из списка" });

        var passport = InputValidator.NormalizePassport(dto.PassportNumber);
        if (await _db.Employees.AnyAsync(e => e.PassportNumber == passport))
            return Conflict(new { error = "Сотрудник с такими паспортными данными уже существует" });

        var position = await _db.Positions.FindAsync(dto.PositionId);
        if (position == null)
            return NotFound(new { error = "Должность не найдена" });

        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var employee = new Employee
            {
                FullName = dto.FullName.Trim(),
                BirthDate = dto.BirthDate.Date,
                PassportNumber = passport,
                Address = dto.Address.Trim(),
                Phone = phone,
                Education = dto.Education,
                IsActive = true
            };
            _db.Employees.Add(employee);
            await _db.SaveChangesAsync();

            var movement = new StaffMovement
            {
                EmployeeId = employee.EmployeeId,
                PositionId = position.PositionId,
                MovementType = "Прием",
                MovementDate = (dto.HireDate ?? DateTime.Today).Date,
                Reason = "Прием на работу"
            };
            _db.StaffMovements.Add(movement);
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            return CreatedAtAction(nameof(GetById), new { id = employee.EmployeeId },
                new { employeeId = employee.EmployeeId, movementId = movement.MovementId, message = "Сотрудник принят" });
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync();
            return Conflict(new { error = "Не удалось сохранить данные: возможно, такой паспорт уже внесён" });
        }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = HrRoles)]
    public async Task<IActionResult> Update(int id, [FromBody] EmployeeUpdateDto dto)
    {
        var e = await _db.Employees.FindAsync(id);
        if (e == null) return NotFound(new { error = "Сотрудник не найден" });

        if (!InputValidator.IsValidFullName(dto.FullName))
            return BadRequest(new { error = "ФИО должно состоять из букв, пробелов и дефисов (не менее двух слов)" });
        var phone = InputValidator.NormalizePhone(dto.Phone);
        if (phone.Length != 12)
            return BadRequest(new { error = "Телефон должен состоять из кода +7 и 10 цифр" });
        if (string.IsNullOrWhiteSpace(dto.Address))
            return BadRequest(new { error = "Укажите адрес" });
        if (!InputValidator.IsValidEducation(dto.Education))
            return BadRequest(new { error = "Выберите образование из списка" });

        e.FullName = dto.FullName.Trim();
        e.Phone = phone;
        e.Address = dto.Address.Trim();
        e.Education = dto.Education;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id:int}/transfer")]
    [Authorize(Roles = HrRoles)]
    public async Task<IActionResult> Transfer(int id, [FromBody] TransferDto dto)
    {
        var e = await _db.Employees.FindAsync(id);
        if (e == null) return NotFound(new { error = "Сотрудник не найден" });
        if (!e.IsActive) return Conflict(new { error = "Сотрудник уволен, перевод невозможен" });

        var position = await _db.Positions.FindAsync(dto.PositionId);
        if (position == null) return NotFound(new { error = "Должность не найдена" });

        var currentPositionId = await CurrentPositionId(id);
        if (currentPositionId == dto.PositionId)
            return Conflict(new { error = "Новая должность совпадает с текущей" });

        var reason = string.IsNullOrWhiteSpace(dto.Reason) ? "Перевод на другую должность" : dto.Reason.Trim();
        _db.StaffMovements.Add(new StaffMovement
        {
            EmployeeId = id,
            PositionId = position.PositionId,
            MovementType = "Перевод",
            MovementDate = (dto.TransferDate ?? DateTime.Today).Date,
            Reason = reason
        });
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id:int}/dismiss")]
    [Authorize(Roles = HrRoles)]
    public async Task<IActionResult> Dismiss(int id, [FromBody] DismissDto dto)
    {
        var e = await _db.Employees.FindAsync(id);
        if (e == null) return NotFound(new { error = "Сотрудник не найден" });
        if (!e.IsActive) return Conflict(new { error = "Сотрудник уже уволен" });
        if (string.IsNullOrWhiteSpace(dto.Reason) || dto.Reason.Trim().Length < 3)
            return BadRequest(new { error = "Укажите причину увольнения" });

        var currentPositionId = await CurrentPositionId(id);
        if (currentPositionId == 0)
            return Conflict(new { error = "У сотрудника нет записи о приёме" });

        await using var transaction = await _db.Database.BeginTransactionAsync();
        _db.StaffMovements.Add(new StaffMovement
        {
            EmployeeId = id,
            PositionId = currentPositionId,
            MovementType = "Увольнение",
            MovementDate = (dto.DismissDate ?? DateTime.Today).Date,
            Reason = dto.Reason.Trim()
        });
        e.IsActive = false;
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
        return NoContent();
    }

    private async Task<int> CurrentPositionId(int employeeId)
        => await _db.StaffMovements
            .Where(m => m.EmployeeId == employeeId)
            .OrderByDescending(m => m.MovementDate).ThenByDescending(m => m.MovementId)
            .Select(m => m.PositionId).FirstOrDefaultAsync();
}
