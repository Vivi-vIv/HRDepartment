using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HRDepartment.Api.Models;
using Microsoft.IdentityModel.Tokens;

namespace HRDepartment.Api.Services;

public class TokenService
{
    private readonly IConfiguration _config;

    public TokenService(IConfiguration config) => _config = config;

    public (string Token, DateTime Expires) Create(User user, string roleName)
    {
        var keyText = _config["Jwt:Key"] ?? throw new InvalidOperationException("Не задан Jwt:Key");
        var hours = _config.GetValue<int?>("Jwt:ExpireHours") ?? 8;
        var expires = DateTime.UtcNow.AddHours(hours);
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyText)), SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim("sub", user.UserId.ToString()),
            new Claim("unique_name", user.Login),
            new Claim("role", roleName)
        };
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: credentials);
        return (new JwtSecurityTokenHandler().WriteToken(token), expires);
    }
}
