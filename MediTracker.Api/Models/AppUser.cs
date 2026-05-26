namespace MediTracker.Api.Models;

public sealed class AppUser
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? AuthToken { get; set; }

    public List<MedicineItem> Medicines { get; set; } = new();
}
