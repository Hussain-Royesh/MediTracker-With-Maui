using System.Net.Http.Json;

namespace MediTracker.Services;

public sealed class AuthService(HttpClient httpClient)
{
    public async Task<AuthResult> LoginAsync(string email, string password)
    {
        var response = await httpClient.PostAsJsonAsync("api/auth/login", new AuthRequest(email, password));
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<AuthResult>())!;
    }

    public async Task<AuthResult> RegisterAsync(string fullName, string email, string password)
    {
        var response = await httpClient.PostAsJsonAsync("api/auth/register", new RegisterRequest(fullName, email, password));
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<AuthResult>())!;
    }

    public async Task SaveSessionAsync(AuthResult result)
    {
        ApiSession.Set(result.Token, result.UserId, result.FullName, result.Email);
        await SecureStorage.SetAsync(nameof(ApiSession.Token), result.Token);
        await SecureStorage.SetAsync(nameof(ApiSession.UserId), result.UserId.ToString());
        await SecureStorage.SetAsync(nameof(ApiSession.FullName), result.FullName);
        await SecureStorage.SetAsync(nameof(ApiSession.Email), result.Email);
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var message = await response.Content.ReadAsStringAsync();
        throw new InvalidOperationException(string.IsNullOrWhiteSpace(message) ? "Request failed." : message);
    }
}

public sealed record AuthRequest(string Email, string Password);
public sealed record RegisterRequest(string FullName, string Email, string Password);
public sealed record AuthResult(int UserId, string FullName, string Email, string Token);
