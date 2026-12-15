using HRDepartment.Api.Data;
using HRDepartment.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRDepartment.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ReportsController(AppDbContext db) => _db = db;

    [HttpGet("movements")]
    public async Task<IActionResult> Movements(
        [FromQuery(Name = "from")] DateTime fromDate, [FromQuery(Name = "to")] DateTime toDate)
    {
        var f = fromDate.Date;
        var t = toDate.Date;
        if (f > t)
            return BadRequest(new { error = "Дата начала периода не может быть позже даты окончания" });

        var items = await _db.StaffMovements.AsNoTracking()
            .Where(m => m.MovementDate >= f && m.MovementDate <= t)
            .OrderBy(m => m.MovementDate).ThenBy(m => m.MovementId)
            .Select(m => new ReportItemDto
            {
                MovementId = m.MovementId,
                MovementDate = m.MovementDate,
                EmployeeName = m.Employee!.FullName,
                PositionTitle = m.Position!.Title,
                MovementType = m.MovementType,
                Reason = m.Reason
            }).ToListAsync();

        return Ok(new ReportDto
        {
            From = f,
            To = t,
            Items = items,
            Totals = new ReportTotalsDto
            {
                Total = items.Count,
                Hired = items.Count(i => i.MovementType == "Прием"),
                Transferred = items.Count(i => i.MovementType == "Перевод"),
                Dismissed = items.Count(i => i.MovementType == "Увольнение")
            }
        });
    }
}
