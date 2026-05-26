using System.Net.Http.Json;
using MediTracker.Models;

namespace MediTracker.Services;

public sealed class MedicineService(HttpClient httpClient)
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

    public async Task<List<Medicine>> GetAllAsync()
    {
        using var request = CreateRequest(HttpMethod.Get, "api/medicines");
        using var response = await httpClient.SendAsync(request);
        await EnsureSuccessAsync(response);

        var medicines = await response.Content.ReadFromJsonAsync<List<MedicineDto>>();
        return medicines?.Select(x => new Medicine
        {
            Id = x.Id,
            Name = x.Name,
            Dosage = x.Dosage,
            Notes = x.Notes,
            ReminderTime = x.ReminderTime,
            IsTaken = x.IsTaken
        }).ToList() ?? [];
    }

    public async Task<Medicine> CreateAsync(string name, string? dosage = null, string? notes = null, TimeSpan? reminderTime = null, bool isTaken = false)
    {
        using var request = CreateRequest(HttpMethod.Post, "api/medicines");
        request.Content = JsonContent.Create(new MedicineRequest(name, dosage, notes, reminderTime, isTaken));
        using var response = await httpClient.SendAsync(request);
        await EnsureSuccessAsync(response);

        var created = (await response.Content.ReadFromJsonAsync<MedicineDto>())!;
        return new Medicine
        {
            Id = created.Id,
            Name = created.Name,
            Dosage = created.Dosage,
            Notes = created.Notes,
            ReminderTime = created.ReminderTime,
            IsTaken = created.IsTaken
        };
    }

    public async Task UpdateAsync(Medicine medicine)
    {
        using var request = CreateRequest(HttpMethod.Put, $"api/medicines/{medicine.Id}");
        request.Content = JsonContent.Create(new MedicineRequest(medicine.Name, medicine.Dosage, medicine.Notes, medicine.ReminderTime, medicine.IsTaken));
        using var response = await httpClient.SendAsync(request);
        await EnsureSuccessAsync(response);
    }

    public async Task DeleteAsync(Medicine medicine)
    {
        using var request = CreateRequest(HttpMethod.Delete, $"api/medicines/{medicine.Id}");
        using var response = await httpClient.SendAsync(request);
        await EnsureSuccessAsync(response);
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

public sealed record MedicineRequest(string Name, string? Dosage, string? Notes, TimeSpan? ReminderTime, bool IsTaken);
public sealed record MedicineDto(int Id, string Name, string? Dosage, string? Notes, TimeSpan? ReminderTime, bool IsTaken, DateTime CreatedUtc);
