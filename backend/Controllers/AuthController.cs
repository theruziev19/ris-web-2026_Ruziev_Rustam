using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

public sealed record LoginRequest(
    [Required, MaxLength(80)] string Login,
    [Required, MaxLength(256)] string Password);

public sealed record SessionInfo(int Id, string Name, string Role);

[ApiController]
[Route("api/auth")]
public sealed class AuthController(AppDbContext db, IPasswordHasher<User> hasher) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<SessionInfo>> Login(LoginRequest input)
    {
        var login = input.Login.Trim().ToLowerInvariant();
        var account = await db.Users.SingleOrDefaultAsync(u => u.Login == login);
        if (account?.PasswordHash is null ||
            hasher.VerifyHashedPassword(account, account.PasswordHash, input.Password)
                == PasswordVerificationResult.Failed)
            return Unauthorized();

        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, account.Id.ToString()),
            new Claim(ClaimTypes.Name, account.Name),
            new Claim(ClaimTypes.Role, account.Role)
        }, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
        return new SessionInfo(account.Id, account.Name, account.Role);
    }

    [Authorize]
    [HttpGet("me")]
    public SessionInfo Me() => new(
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
        User.Identity!.Name!, User.FindFirstValue(ClaimTypes.Role)!);

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return NoContent();
    }
}
