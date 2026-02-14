using System.Globalization;
using System.Net.Http.Json;
using RamziBazaz.Core.DTOs;

namespace RamziBazaz.Web.Services;

public class ContentBlockApiService
{
    private readonly HttpClient _http;

    public ContentBlockApiService(IHttpClientFactory factory)
        => _http = factory.CreateClient("RamziApi");

    private static string Culture() => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

    // =========================
    // Public: get enabled blocks for a page
    // GET: api/contentblocks/page/{pageId}
    // =========================
    public async Task<List<ContentBlockDto>> GetForPageAsync(Guid pageId)
    {
        var url = $"api/contentblocks/page/{pageId}?culture={Culture()}";

        var res = await _http.GetFromJsonAsync<ApiResponse<IReadOnlyList<ContentBlockDto>>>(url);

        return (res?.Data ?? Array.Empty<ContentBlockDto>()).ToList();
    }

    // =========================
    // Admin: list all blocks for a page (enabled + disabled)
    // GET: api/contentblocks/admin/page/{pageId}
    // =========================
    public async Task<List<ContentBlockDto>> AdminGetForPageAsync(Guid pageId)
    {
        var url = $"api/contentblocks/admin/page/{pageId}?culture={Culture()}";

        var res = await _http.GetFromJsonAsync<ApiResponse<IReadOnlyList<ContentBlockDto>>>(url);

        return (res?.Data ?? Array.Empty<ContentBlockDto>()).ToList();
    }

    // =========================
    // Admin: get block for edit
    // GET: api/contentblocks/admin/{id}
    // =========================
    public async Task<ContentBlockUpsertDto?> AdminGetAsync(Guid id)
    {
        var res = await _http.GetFromJsonAsync<ApiResponse<ContentBlockUpsertDto>>(
            $"api/contentblocks/admin/{id}?culture={Culture()}");

        return res?.Data;
    }

    // =========================
    // Admin: create
    // POST: api/contentblocks/admin
    // =========================
    public async Task<ApiResponse<object>> AdminCreateAsync(ContentBlockUpsertDto dto)
    {
        var httpRes = await _http.PostAsJsonAsync("api/contentblocks/admin", dto);
        var body = await httpRes.Content.ReadFromJsonAsync<ApiResponse<object>>();

        return body ?? new ApiResponse<object>
        {
            Success = httpRes.IsSuccessStatusCode,
            Message = httpRes.IsSuccessStatusCode ? "Created" : "Request failed"
        };
    }

    // =========================
    // Admin: update
    // PUT: api/contentblocks/admin/{id}
    // =========================
    public async Task<ApiResponse<object>> AdminUpdateAsync(Guid id, ContentBlockUpsertDto dto)
    {
        var httpRes = await _http.PutAsJsonAsync($"api/contentblocks/admin/{id}", dto);
        var body = await httpRes.Content.ReadFromJsonAsync<ApiResponse<object>>();

        return body ?? new ApiResponse<object>
        {
            Success = httpRes.IsSuccessStatusCode,
            Message = httpRes.IsSuccessStatusCode ? "Updated" : "Request failed"
        };
    }

    // =========================
    // Admin: delete
    // DELETE: api/contentblocks/admin/{id}
    // =========================
    public async Task<ApiResponse<object>> AdminDeleteAsync(Guid id)
    {
        var httpRes = await _http.DeleteAsync($"api/contentblocks/admin/{id}");
        var body = await httpRes.Content.ReadFromJsonAsync<ApiResponse<object>>();

        return body ?? new ApiResponse<object>
        {
            Success = httpRes.IsSuccessStatusCode,
            Message = httpRes.IsSuccessStatusCode ? "Deleted" : "Request failed"
        };
    }
}
