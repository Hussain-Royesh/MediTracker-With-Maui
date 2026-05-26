namespace MediTracker.Api.Models;

public sealed record RegisterRequest(string FullName, string Email, string Password);
public sealed record LoginRequest(string Email, string Password);
public sealed record AuthResponse(int UserId, string FullName, string Email, string Token);
