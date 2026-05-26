namespace MediTracker.Api.Models;

public sealed record MedicineRequest(string Name, string? Dosage, string? Notes, TimeSpan? ReminderTime, bool IsTaken);
public sealed record MedicineResponse(int Id, string Name, string? Dosage, string? Notes, TimeSpan? ReminderTime, bool IsTaken, DateTime CreatedUtc);
