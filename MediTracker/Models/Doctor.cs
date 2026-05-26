namespace MediTracker.Models;

public sealed class Doctor
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string WhatsAppNumber { get; set; } = string.Empty;
    public string ClinicName { get; set; } = string.Empty;
    public string AvailableDays { get; set; } = string.Empty;
    public string AvailableTime { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
