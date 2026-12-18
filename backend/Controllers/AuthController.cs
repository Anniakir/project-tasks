using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using backend.Data;
using backend.Dtos;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;

    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _context.Users
    .Include(u => u.RoleRef)
    .FirstOrDefaultAsync(u => u.Username == request.Username);
        
        // Проверяем, существует ли пользователь и совпадает ли хэш пароля
        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return Unauthorized(new { error = "Неверный логин или пароль" }); // 401
        }

        // Генерируем JWT-токен
        var tokenHandler = new JwtSecurityTokenHandler();
        var jwtKey = "super_secret_key_1234567890123456";
        var key = Encoding.ASCII.GetBytes(jwtKey);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role) // Сохраняем роль в токен!
            }),
            Expires = DateTime.UtcNow.AddHours(2), // Токен живет 2 часа
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        
        return Ok(new
        {
            Token = tokenHandler.WriteToken(token),
            User = new { user.Id, user.FullName, user.Username, user.Role }
        });
    }
}