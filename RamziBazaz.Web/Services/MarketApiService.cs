using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using RamziBazaz.Core.DTOs;

namespace RamziBazaz.Web.Services;

public class MarketApiService
{
    private readonly HttpClient _http;

    public MarketApiService(IHttpClientFactory factory)
    {
        _http = factory.CreateClient("RamziApi");
    }

    // =========================
    // GET ALL MARKETS (ApiResponse)
    // =========================
    public async Task<List<MarketDto>> GetAllAsync()
    {
        var res = await _http.GetFromJsonAsync<ApiResponse<IReadOnlyList<MarketDto>>>("api/markets");
        return (res?.Data ?? Array.Empty<MarketDto>()).ToList();
    }

    // =========================
    // GET MARKET BY ID (ApiResponse)
    // =========================
    public async Task<MarketDto?> GetByIdAsync(Guid id)
    {
        var httpRes = await _http.GetAsync($"api/markets/{id}");
        if (!httpRes.IsSuccessStatusCode) return null;

        var res = await httpRes.Content.ReadFromJsonAsync<ApiResponse<MarketDto>>();
        return res?.Data;
    }

    // =========================
    // GET MARKETS BY CITY (ApiResponse)
    // =========================
    public async Task<List<MarketDto>> GetByCityIdAsync(Guid cityId)
    {
        var res = await _http.GetFromJsonAsync<ApiResponse<IReadOnlyList<MarketDto>>>($"api/markets/by-city/{cityId}");
        return (res?.Data ?? Array.Empty<MarketDto>()).ToList();
    }

    // =========================
    // CREATE MARKET
    // (Your API returns CreatedAtAction with entity => bool is OK)
    // =========================
    public async Task<bool> CreateAsync(MarketDto dto)
    {
        var httpRes = await _http.PostAsJsonAsync("api/markets", dto);
        return httpRes.IsSuccessStatusCode;
    }

    // =========================
    // UPDATE MARKET
    // (Your API returns NoContent => bool is OK)
    // =========================
    public async Task<bool> UpdateAsync(Guid id, MarketDto dto)
    {
        var httpRes = await _http.PutAsJsonAsync($"api/markets/{id}", dto);
        return httpRes.IsSuccessStatusCode;
    }

    // =========================
    // UPLOAD IMAGE FOR MARKET
    // UploadController returns ApiResponse<string>
    // =========================
    public async Task<string?> UploadImageAsync(IFormFile file)
    {
        using var content = new MultipartFormDataContent();
        content.Add(new StreamContent(file.OpenReadStream()), "file", file.FileName);

        var httpRes = await _http.PostAsync("api/upload/market", content);
        if (!httpRes.IsSuccessStatusCode) return null;

        var res = await httpRes.Content.ReadFromJsonAsync<ApiResponse<string>>();
        return res?.Data;
    }

    // =========================
    // DELETE MARKET (soft delete)
    // (Your API returns NoContent => bool is OK)
    // =========================
    public async Task<bool> DeleteAsync(Guid id)
    {
        var httpRes = await _http.DeleteAsync($"api/markets/{id}");
        return httpRes.IsSuccessStatusCode;
    }
}
