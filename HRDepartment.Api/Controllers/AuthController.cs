using HRDepartment.Api.Data;
using HRDepartment.Api.DTOs;
using HRDepartment.Api.Services;
using HRDepartment.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRDepartment.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly TokenService _tokens;

    public AuthController(AppDbContext db, TokenService tokens)
    {
        _db = db;
        _tokens = tokens;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Login) || string.IsNullOrEmpty(dto.Password))
            return BadRequest(new { error = "Введите логин и пароль" });

        var login = dto.Login.Trim();
        var user = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Login == login);
        if (user == null || !user.IsActive || !PasswordService.Verify(dto.Password, user.PasswordHash))
            return Unauthorized(new { error = "Неверный логин или пароль" });

        var (token, expires) = _tokens.Create(user, user.Role!.RoleName);
        return Ok(new { token, login = user.Login, role = user.Role.RoleName, expiresAt = expires });
    }
}
