using MediTracker.Api.Data;
using MediTracker.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MediTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController : ControllerBase
{
    private readonly MediTrackerDbContext _db;
    private readonly PasswordHasher<AppUser> _passwordHasher = new();

    public AuthController(MediTrackerDbContext db)
    {
        _db = db;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await _db.Users.AnyAsync(x => x.Email == email))
        {
            return Conflict("An account with this email already exists.");
        }

        var user = new AppUser
        {
            FullName = request.FullName.Trim(),
            Email = email
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
        user.AuthToken = Guid.NewGuid().ToString("N");

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return Ok(new AuthResponse(user.Id, user.FullName, user.Email, user.AuthToken));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.SingleOrDefaultAsync(x => x.Email == email);

        if (user is null)
        {
            return Unauthorized("Invalid email or password.");
        }

        var verifyResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verifyResult == PasswordVerificationResult.Failed)
        {
            return Unauthorized("Invalid email or password.");
        }

        user.AuthToken = Guid.NewGuid().ToString("N");
        await _db.SaveChangesAsync();

        return Ok(new AuthResponse(user.Id, user.FullName, user.Email, user.AuthToken));
    }
}
