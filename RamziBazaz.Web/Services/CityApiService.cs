using System.Net.Http.Json;
using RamziBazaz.Core.DTOs;

namespace RamziBazaz.Web.Services;

public class CityApiService
{
    private readonly HttpClient _http;

    public CityApiService(IHttpClientFactory factory)
    {
        _http = factory.CreateClient("RamziApi");
    }

    // =========================
    // GET ALL
    // GET: api/cities
    // =========================
    public async Task<List<CityDto>> GetCitiesAsync()
    {
        var res = await _http.GetFromJsonAsync<ApiResponse<IReadOnlyList<CityDto>>>("api/cities");
        return (res?.Data ?? Array.Empty<CityDto>()).ToList();
    }

    // =========================
    // GET BY SLUG
    // GET: api/cities/by-slug/{slug}
    // =========================
    public async Task<CityDto?> GetCityBySlugAsync(string slug)
    {
        var res = await _http.GetFromJsonAsync<ApiResponse<CityDto>>(
            $"api/cities/by-slug/{Uri.EscapeDataString(slug)}");

        return res?.Data;
    }

    // =========================
    // GET BY ID
    // GET: api/cities/{id}
    // =========================
    public async Task<CityDto?> GetCityByIdAsync(Guid id)
    {
        var res = await _http.GetFromJsonAsync<ApiResponse<CityDto>>($"api/cities/{id}");
        return res?.Data;
    }

    // =========================
    // CREATE
    // POST: api/cities
    // =========================
    public async Task<ApiResponse<object>> CreateCityAsync(CityDto city)
    {
        var httpRes = await _http.PostAsJsonAsync("api/cities", city);
        var body = await httpRes.Content.ReadFromJsonAsync<ApiResponse<object>>();

        return body ?? new ApiResponse<object>
        {
            Success = httpRes.IsSuccessStatusCode,
            Message = httpRes.IsSuccessStatusCode ? "Created" : "Request failed"
        };
    }

    // =========================
    // UPDATE
    // PUT: api/cities/{id}
    // =========================
    public async Task<ApiResponse<object>> UpdateCityAsync(Guid id, CityDto city)
    {
        var httpRes = await _http.PutAsJsonAsync($"api/cities/{id}", city);
        var body = await httpRes.Content.ReadFromJsonAsync<ApiResponse<object>>();

        return body ?? new ApiResponse<object>
        {
            Success = httpRes.IsSuccessStatusCode,
            Message = httpRes.IsSuccessStatusCode ? "Updated" : "Request failed"
        };
    }

    // =========================
    // DELETE (soft)
    // DELETE: api/cities/{id}
    // =========================
    public async Task<ApiResponse<object>> SoftDeleteCityAsync(Guid id)
    {
        var httpRes = await _http.DeleteAsync($"api/cities/{id}");
        var body = await httpRes.Content.ReadFromJsonAsync<ApiResponse<object>>();

        return body ?? new ApiResponse<object>
        {
            Success = httpRes.IsSuccessStatusCode,
            Message = httpRes.IsSuccessStatusCode ? "Deleted" : "Request failed"
        };
    }
}
