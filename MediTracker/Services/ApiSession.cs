namespace MediTracker.Services;

public static class ApiSession
{
    public static string? Token { get; private set; }
    public static int UserId { get; private set; }
    public static string? FullName { get; private set; }
    public static string? Email { get; private set; }

    public static void Set(string token, int userId, string fullName, string email)
    {
        Token = token;
        UserId = userId;
        FullName = fullName;
        Email = email;
    }

    public static void Clear()
    {
        Token = null;
        UserId = 0;
        FullName = null;
        Email = null;
    }
}
