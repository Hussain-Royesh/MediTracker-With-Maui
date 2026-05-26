using MediTracker.Api.Data;
using MediTracker.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MediTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class MedicinesController : ControllerBase
{
    private readonly MediTrackerDbContext _db;

    public MedicinesController(MediTrackerDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<MedicineResponse>>> GetAll([FromHeader(Name = "X-Auth-Token")] string? token)
    {
        var user = await GetUserAsync(token);
        if (user is null)
        {
            return Unauthorized();
        }

        var medicines = await _db.Medicines
            .Where(x => x.UserId == user.Id)
            .OrderByDescending(x => x.CreatedUtc)
            .Select(x => new MedicineResponse(x.Id, x.Name, x.Dosage, x.Notes, x.ReminderTime, x.IsTaken, x.CreatedUtc))
            .ToListAsync();

        return Ok(medicines);
    }

    [HttpPost]
    public async Task<ActionResult<MedicineResponse>> Create([FromHeader(Name = "X-Auth-Token")] string? token, [FromBody] MedicineRequest request)
    {
        var user = await GetUserAsync(token);
        if (user is null)
        {
            return Unauthorized();
        }

        var medicine = new MedicineItem
        {
            UserId = user.Id,
            Name = request.Name.Trim(),
            Dosage = string.IsNullOrWhiteSpace(request.Dosage) ? null : request.Dosage.Trim(),
            Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim(),
            ReminderTime = request.ReminderTime,
            IsTaken = request.IsTaken,
            CreatedUtc = DateTime.UtcNow
        };

        _db.Medicines.Add(medicine);
        await _db.SaveChangesAsync();

        return Ok(new MedicineResponse(medicine.Id, medicine.Name, medicine.Dosage, medicine.Notes, medicine.ReminderTime, medicine.IsTaken, medicine.CreatedUtc));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromHeader(Name = "X-Auth-Token")] string? token, [FromBody] MedicineRequest request)
    {
        var user = await GetUserAsync(token);
        if (user is null)
        {
            return Unauthorized();
        }

        var medicine = await _db.Medicines.SingleOrDefaultAsync(x => x.Id == id && x.UserId == user.Id);
        if (medicine is null)
        {
            return NotFound();
        }

        medicine.Name = request.Name.Trim();
        medicine.Dosage = string.IsNullOrWhiteSpace(request.Dosage) ? null : request.Dosage.Trim();
        medicine.Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
        medicine.ReminderTime = request.ReminderTime;
        medicine.IsTaken = request.IsTaken;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, [FromHeader(Name = "X-Auth-Token")] string? token)
    {
        var user = await GetUserAsync(token);
        if (user is null)
        {
            return Unauthorized();
        }

        var medicine = await _db.Medicines.SingleOrDefaultAsync(x => x.Id == id && x.UserId == user.Id);
        if (medicine is null)
        {
            return NotFound();
        }

        _db.Medicines.Remove(medicine);
        await _db.SaveChangesAsync();
        return NoContent();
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
