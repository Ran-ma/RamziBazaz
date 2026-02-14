using System.Net.Http.Json;
using RamziBazaz.Core.DTOs;

namespace RamziBazaz.Web.Services;

public class UserApiService
{
    private readonly HttpClient _http;

    public UserApiService(IHttpClientFactory factory)
    {
        _http = factory.CreateClient("RamziApi");
    }

    // =========================
    // GET ALL USERS (Admin)
    // =========================
    public async Task<List<UserDto>> GetAllAsync()
    {
        var res = await _http.GetFromJsonAsync<ApiResponse<IReadOnlyList<UserDto>>>("api/users");
        return (res?.Data ?? Array.Empty<UserDto>()).ToList();
    }

    // =========================
    // GET USER BY ID
    // =========================
    public async Task<UserDto?> GetByIdAsync(Guid id)
    {
        var httpRes = await _http.GetAsync($"api/users/{id}");
        if (!httpRes.IsSuccessStatusCode) return null;

        var res = await httpRes.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
        return res?.Data;
    }

    // =========================
    // DELETE USER (Soft delete)
    // =========================
    public async Task<bool> DeleteAsync(Guid id)
    {
        var httpRes = await _http.DeleteAsync($"api/users/{id}");
        return httpRes.IsSuccessStatusCode;
    }
}
