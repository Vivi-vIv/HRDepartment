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
[Authorize(Roles = "Администратор")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;

    public UsersController(AppDbContext db) => _db = db;

    private int CurrentUserId => int.TryParse(User.FindFirst("sub")?.Value, out var id) ? id : 0;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserListDto>>> GetAll()
    {
        var list = await _db.Users.AsNoTracking().OrderBy(u => u.Login)
            .Select(u => new UserListDto
            {
                UserId = u.UserId, Login = u.Login, RoleId = u.RoleId,
                RoleName = u.Role!.RoleName, IsActive = u.IsActive
            }).ToListAsync();
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var u = await _db.Users.AsNoTracking().Where(x => x.UserId == id)
            .Select(x => new UserListDto
            {
                UserId = x.UserId, Login = x.Login, RoleId = x.RoleId,
                RoleName = x.Role!.RoleName, IsActive = x.IsActive
            }).FirstOrDefaultAsync();
        if (u == null) return NotFound(new { error = "Пользователь не найден" });
        return Ok(u);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UserCreateDto dto)
    {
        if (!InputValidator.IsValidLogin(dto.Login))
            return BadRequest(new { error = "Логин: не менее 3 символов, латиница, цифры и знаки «_», «.», «-»" });
        if (!InputValidator.IsValidPassword(dto.Password))
            return BadRequest(new { error = "Пароль должен содержать не менее 6 символов" });
        if (await _db.Roles.FindAsync(dto.RoleId) == null)
            return NotFound(new { error = "Роль не найдена" });
        if (await _db.Users.AnyAsync(u => u.Login == dto.Login))
            return Conflict(new { error = "Пользователь с таким логином уже существует" });

        var user = new User
        {
            Login = dto.Login,
            PasswordHash = PasswordService.Hash(dto.Password),
            RoleId = dto.RoleId,
            IsActive = true
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = user.UserId }, new { userId = user.UserId });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UserUpdateDto dto)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound(new { error = "Пользователь не найден" });
        if (await _db.Roles.FindAsync(dto.RoleId) == null)
            return NotFound(new { error = "Роль не найдена" });
        if (id == CurrentUserId && (!dto.IsActive || dto.RoleId != user.RoleId))
            return Conflict(new { error = "Нельзя отключить или изменить роль собственной учётной записи" });
        if (!string.IsNullOrEmpty(dto.Password))
        {
            if (!InputValidator.IsValidPassword(dto.Password))
                return BadRequest(new { error = "Пароль должен содержать не менее 6 символов" });
            user.PasswordHash = PasswordService.Hash(dto.Password);
        }
        user.RoleId = dto.RoleId;
        user.IsActive = dto.IsActive;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound(new { error = "Пользователь не найден" });
        if (id == CurrentUserId)
            return Conflict(new { error = "Нельзя удалить собственную учётную запись" });
        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
