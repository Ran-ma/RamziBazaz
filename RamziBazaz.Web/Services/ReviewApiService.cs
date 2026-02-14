using System.Net.Http.Json;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Core.Enums;

namespace RamziBazaz.Web.Services;

public class ReviewApiService
{
    private readonly HttpClient _http;

    public ReviewApiService(IHttpClientFactory factory)
    {
        _http = factory.CreateClient("RamziApi");
    }

    // =========================
    // GET BY ENTITY
    // GET: api/reviews/by-entity?entityType=...&entityId=...
    // =========================
    public async Task<List<ReviewDto>> GetByEntityAsync(ReviewEntityType entityType, Guid entityId)
    {
        var url = $"api/reviews/by-entity?entityType={entityType}&entityId={entityId}";

        // Preferred (Option A)
        var wrapped = await _http.GetFromJsonAsync<ApiResponse<IReadOnlyList<ReviewDto>>>(url);
        if (wrapped?.Data != null)
            return wrapped.Data.ToList();

        // Fallback (if endpoint still returns raw list)
        var raw = await _http.GetFromJsonAsync<List<ReviewDto>>(url);
        return raw ?? [];
    }

    // =========================
    // ADMIN GET ALL
    // GET: api/reviews/admin
    // =========================
    public async Task<List<ReviewDto>> AdminGetAllAsync()
    {
        // Preferred (Option A)
        var wrapped = await _http.GetFromJsonAsync<ApiResponse<IReadOnlyList<ReviewDto>>>("api/reviews/admin");
        if (wrapped?.Data != null)
            return wrapped.Data.ToList();

        // Fallback
        var raw = await _http.GetFromJsonAsync<List<ReviewDto>>("api/reviews/admin");
        return raw ?? [];
    }

    // =========================
    // ADMIN MODERATE (hide/unhide)
    // PUT: api/reviews/{id}/moderate
    // usually returns NoContent
    // =========================
    public async Task<bool> SetHiddenAsync(Guid id, bool isHidden)
    {
        var res = await _http.PutAsJsonAsync(
            $"api/reviews/{id}/moderate",
            new ReviewDto { IsHidden = isHidden });

        return res.IsSuccessStatusCode;
    }

    // =========================
    // CREATE REVIEW
    // POST: api/reviews
    // usually returns CreatedAtAction
    // =========================
    public async Task<bool> CreateAsync(ReviewDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/reviews", dto);
        return res.IsSuccessStatusCode;
    }

    // =========================
    // DELETE REVIEW (soft)
    // DELETE: api/reviews/{id}
    // usually returns NoContent
    // =========================
    public async Task<bool> SoftDeleteAsync(Guid id)
    {
        var res = await _http.DeleteAsync($"api/reviews/{id}");
        return res.IsSuccessStatusCode;
    }
}
