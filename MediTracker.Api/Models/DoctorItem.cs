namespace MediTracker.Api.Models;

public sealed class DoctorItem
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string WhatsAppNumber { get; set; } = string.Empty;
    public string ClinicName { get; set; } = string.Empty;
    public string AvailableDays { get; set; } = string.Empty;
    public string AvailableTime { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}
