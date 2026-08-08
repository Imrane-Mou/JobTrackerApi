using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using JobTrackerApi.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace JobTrackerApi.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;
    private static readonly PasswordHasher<string> Hasher = new();

    public AuthController(IConfiguration config) => _config = config;

    [HttpPost("login")]
    public IActionResult Login(LoginDto dto)
    {
        var username = _config["Auth:Username"];
        var passwordHash = _config["Auth:PasswordHash"];

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(passwordHash))
            return StatusCode(500, "Auth is not configured. Set Auth:Username and Auth:PasswordHash.");

        var valid = dto.Username == username
            && Hasher.VerifyHashedPassword(username, passwordHash, dto.Password) == PasswordVerificationResult.Success;

        if (!valid) return Unauthorized(new { message = "Invalid username or password" });

        var key = _config["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key is not configured");
        var issuer = _config["Jwt:Issuer"] ?? "JobTrackerApi";
        var expires = DateTime.UtcNow.AddHours(8);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: issuer,
            claims: new[] { new Claim(ClaimTypes.Name, username) },
            expires: expires,
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256));

        return Ok(new LoginResponseDto(new JwtSecurityTokenHandler().WriteToken(token), expires));
    }

    // Convenience: POST { "username": "x", "password": "y" } here once, locally,
    // to get the hash to paste into Auth:PasswordHash. Not meant to be exposed publicly long-term.
    [HttpPost("hash-password")]
    public IActionResult HashPassword(LoginDto dto) => Ok(new { hash = Hasher.HashPassword(dto.Username, dto.Password) });
}
