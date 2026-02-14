using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using RamziBazaz.Core.DTOs;

namespace RamziBazaz.Web.Services;

public class HotelApiService
{
    private readonly HttpClient _http;

    public HotelApiService(IHttpClientFactory factory)
    {
        _http = factory.CreateClient("RamziApi");
    }

    // =========================
    // GET ALL Hotels  (ApiResponse<List<HotelDto>> or ApiResponse<IReadOnlyList<HotelDto>>)
    // =========================
    public async Task<List<HotelDto>> GetAllAsync()
    {
        var res = await _http.GetFromJsonAsync<ApiResponse<IReadOnlyList<HotelDto>>>("api/hotels");
        return (res?.Data ?? Array.Empty<HotelDto>()).ToList();
    }

    // =========================
    // GET Hotels BY CITY  (ApiResponse)
    // =========================
    public async Task<List<HotelDto>> GetByCityIdAsync(Guid cityId)
    {
        var res = await _http.GetFromJsonAsync<ApiResponse<IReadOnlyList<HotelDto>>>($"api/hotels/by-city/{cityId}");
        return (res?.Data ?? Array.Empty<HotelDto>()).ToList();
    }

    // =========================
    // GET HOTEL BY ID (ApiResponse)
    // =========================
    public async Task<HotelDto?> GetByIdAsync(Guid id)
    {
        var httpRes = await _http.GetAsync($"api/hotels/{id}");
        if (!httpRes.IsSuccessStatusCode) return null;

        var res = await httpRes.Content.ReadFromJsonAsync<ApiResponse<HotelDto>>();
        return res?.Data;
    }

    // =========================
    // CREATE HOTEL
    // Your API currently returns: CreatedAtAction(..., createdEntity)
    // NOT ApiResponse
    // =========================
    public async Task<bool> CreateAsync(HotelDto dto)
    {
        var httpRes = await _http.PostAsJsonAsync("api/hotels", dto);
        return httpRes.IsSuccessStatusCode;
    }

    // =========================
    // UPDATE HOTEL
    // Your API currently returns: NoContent()
    // NOT ApiResponse
    // =========================
    public async Task<bool> UpdateAsync(Guid id, HotelDto dto)
    {
        var httpRes = await _http.PutAsJsonAsync($"api/hotels/{id}", dto);
        return httpRes.IsSuccessStatusCode;
    }

    // =========================
    // DELETE HOTEL
    // Your API currently returns: NoContent()
    // NOT ApiResponse
    // =========================
    public async Task<bool> DeleteAsync(Guid id)
    {
        var httpRes = await _http.DeleteAsync($"api/hotels/{id}");
        return httpRes.IsSuccessStatusCode;
    }

    // =========================
    // UPLOAD IMAGE FOR HOTEL
    // UploadController (Option A) returns ApiResponse<string>
    // =========================
    public async Task<string?> UploadImageAsync(IFormFile file)
    {
        using var content = new MultipartFormDataContent();
        content.Add(new StreamContent(file.OpenReadStream()), "file", file.FileName);

        var httpRes = await _http.PostAsync("api/upload/hotel", content);
        if (!httpRes.IsSuccessStatusCode) return null;

        var res = await httpRes.Content.ReadFromJsonAsync<ApiResponse<string>>();
        return res?.Data;
    }
}
