namespace MediTracker.Api.Models;

public sealed record DoctorResponse(
    int Id,
    string FullName,
    string Specialization,
    string PhoneNumber,
    string WhatsAppNumber,
    string ClinicName,
    string AvailableDays,
    string AvailableTime,
    bool IsActive);
