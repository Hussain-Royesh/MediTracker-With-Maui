using MediTracker.Api.Data;
using MediTracker.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MediTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class DoctorsController : ControllerBase
{
    private readonly MediTrackerDbContext _db;

    public DoctorsController(MediTrackerDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<DoctorResponse>>> GetAll([FromHeader(Name = "X-Auth-Token")] string? token)
    {
        var user = await GetUserAsync(token);
        if (user is null)
        {
            return Unauthorized();
        }

        var doctors = await _db.Doctors
            .Where(x => x.IsActive)
            .OrderBy(x => x.FullName)
            .Select(x => new DoctorResponse(
                x.Id,
                x.FullName,
                x.Specialization,
                x.PhoneNumber,
                x.WhatsAppNumber,
                x.ClinicName,
                x.AvailableDays,
                x.AvailableTime,
                x.IsActive))
            .ToListAsync();

        return Ok(doctors);
    }

    private async Task<AppUser?> GetUserAsync(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return null;
        }

        return await _db.Users.SingleOrDefaultAsync(x => x.AuthToken == token);
    }
}
