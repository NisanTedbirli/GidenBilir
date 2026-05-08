using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Perspektif.API.Data;
using Perspektif.API.DTOs;
using Perspektif.API.Models;
using Perspektif.API.Services;

namespace Perspektif.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(AppDbContext db, TokenService tokens) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest req)
    {
        if (await db.Users.AnyAsync(u => u.Email == req.Email.ToLower()))
            return BadRequest(new { message = "Bu e-posta adresi zaten kayıtlı." });

        if (!await db.Nationalities.AnyAsync(n => n.Id == req.NationalityId))
            return BadRequest(new { message = "Geçersiz milliyet seçimi." });

        var user = new User
        {
            FullName = req.FullName.Trim(),
            Email = req.Email.ToLower().Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            NationalityId = req.NationalityId
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();

        var full = await db.Users
            .Include(u => u.Nationality)
            .FirstAsync(u => u.Id == user.Id);

        return Ok(BuildAuthResponse(full));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        var user = await db.Users
            .Include(u => u.Nationality)
            .FirstOrDefaultAsync(u => u.Email == req.Email.ToLower());

        if (user == null)
            return Unauthorized(new { message = "Bu e-posta adresiyle kayıtlı bir hesap bulunamadı." });

        if (!BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            return Unauthorized(new { message = "Şifre hatalı. Lütfen tekrar deneyin." });

        return Ok(BuildAuthResponse(user));
    }

    // Token geçerli mi? Kullanıcı hâlâ DB'de var mı?
    [HttpGet("me")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public async Task<IActionResult> Me()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await db.Users.Include(u => u.Nationality).FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null) return NotFound(new { message = "Hesap bulunamadı." });
        return Ok(BuildAuthResponse(user));
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest req)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == req.Email.ToLower());
        if (user == null)
            return NotFound(new { message = "Bu e-posta adresiyle kayıtlı bir hesap bulunamadı." });
        if (req.NewPassword.Length < 6)
            return BadRequest(new { message = "Şifre en az 6 karakter olmalıdır." });

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.NewPassword);
        await db.SaveChangesAsync();
        return Ok(new { message = "Şifreniz başarıyla güncellendi." });
    }

    private AuthResponse BuildAuthResponse(User user) => new(
        Token: tokens.Generate(user),
        UserId: user.Id,
        FullName: user.FullName,
        Email: user.Email,
        NationalityCode: user.Nationality.Code,
        NationalityFlag: user.Nationality.FlagEmoji);
}
