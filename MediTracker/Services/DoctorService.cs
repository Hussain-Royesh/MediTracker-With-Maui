using System.Net.Http.Json;
using MediTracker.Models;

namespace MediTracker.Services;

public sealed class DoctorService(HttpClient httpClient)
{
    private HttpRequestMessage CreateRequest(HttpMethod method, string? uri = null)
    {
        var request = new HttpRequestMessage(method, uri);
        if (!string.IsNullOrWhiteSpace(ApiSession.Token))
        {
            request.Headers.TryAddWithoutValidation("X-Auth-Token", ApiSession.Token);
        }

        return request;
    }

    public async Task<List<Doctor>> GetAllAsync()
    {
        using var request = CreateRequest(HttpMethod.Get, "api/doctors");
        using var response = await httpClient.SendAsync(request);
        await EnsureSuccessAsync(response);

        var doctors = await response.Content.ReadFromJsonAsync<List<DoctorDto>>();
        return doctors?.Select(x => new Doctor
        {
            Id = x.Id,
            FullName = x.FullName,
            Specialization = x.Specialization,
            PhoneNumber = x.PhoneNumber,
            WhatsAppNumber = x.WhatsAppNumber,
            ClinicName = x.ClinicName,
            AvailableDays = x.AvailableDays,
            AvailableTime = x.AvailableTime,
            IsActive = x.IsActive
        }).ToList() ?? [];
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

public sealed record DoctorDto(
    int Id,
    string FullName,
    string Specialization,
    string PhoneNumber,
    string WhatsAppNumber,
    string ClinicName,
    string AvailableDays,
    string AvailableTime,
    bool IsActive);
