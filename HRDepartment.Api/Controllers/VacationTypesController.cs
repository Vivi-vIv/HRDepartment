using HRDepartment.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRDepartment.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VacationTypesController : ControllerBase
{
    private readonly AppDbContext _db;

    public VacationTypesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _db.VacationTypes.AsNoTracking().OrderBy(t => t.VacationTypeId)
            .Select(t => new { vacationTypeId = t.VacationTypeId, typeName = t.TypeName }).ToListAsync();
        return Ok(list);
    }
}
