namespace MediTracker.Api.Models;

public sealed class MedicineItem
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public AppUser? User { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Dosage { get; set; }
    public string? Notes { get; set; }
    public TimeSpan? ReminderTime { get; set; }
    public bool IsTaken { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}
