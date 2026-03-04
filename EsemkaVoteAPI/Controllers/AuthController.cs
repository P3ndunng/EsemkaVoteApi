using EsemkaVote.API.Data;
using EsemkaVote.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EsemkaVote.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly EsemkaVoteContext _context;
    private readonly IConfiguration _config;

    public AuthController(EsemkaVoteContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    /// <summary>Login dan dapatkan JWT token</summary>
    [HttpPost]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Email == request.Email);

        if (employee == null)
            return NotFound("Data not found");

        bool passwordValid = BCrypt.Net.BCrypt.Verify(request.Password, employee.Password);
        if (!passwordValid)
            return Unauthorized("Password salah");

        var token = GenerateJwtToken(employee.EmployeeId, employee.Email, employee.Name);

        return Ok(new LoginResponse
        {
            AccessToken = token,
            TokenType = "Bearer",
            EmployeeId = employee.EmployeeId,
            Name = employee.Name,
            Email = employee.Email
        });
    }

    private string GenerateJwtToken(int employeeId, string email, string name)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim("empID", employeeId.ToString()),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Name, name),
            new Claim(JwtRegisteredClaimNames.Sub, employeeId.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddDays(7),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    [HttpGet("hash")]
        public IActionResult GetHash([FromQuery] string password)
        {
            return Ok(BCrypt.Net.BCrypt.HashPassword(password));
        }

}
