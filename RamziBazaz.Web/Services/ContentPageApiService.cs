using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using RamziBazaz.Core.DTOs;

namespace RamziBazaz.Web.Services;

public class ContentPageApiService
{
    private readonly HttpClient _http;

    public ContentPageApiService(IHttpClientFactory factory)
        => _http = factory.CreateClient("RamziApi");

    private static string Culture() => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

    // =========================
    // Admin: list pages by section
    // GET: api/contentpages/admin/city/{cityId}/section/{section}
    // =========================
    public async Task<List<ContentPageDto>> AdminListBySectionAsync(Guid cityId, string section)
    {
        var url =
            $"api/contentpages/admin/city/{cityId}/section/{WebUtility.UrlEncode(section)}?culture={Culture()}";

        var res = await _http.GetFromJsonAsync<ApiResponse<IReadOnlyList<ContentPageDto>>>(url);

        return (res?.Data ?? Array.Empty<ContentPageDto>()).ToList();
    }

    // =========================
    // Public: page with blocks (IMPORTANT)
    // GET: api/contentpages/city/{cityId}/{slug}
    // returns ContentPageWithBlocksDto
    // =========================
    public async Task<ContentPageWithBlocksDto?> GetByCitySlugAsync(Guid cityId, string slug)
    {
        var url =
            $"api/contentpages/city/{cityId}/{WebUtility.UrlEncode(slug)}?culture={Culture()}";

        var res = await _http.GetFromJsonAsync<ApiResponse<ContentPageWithBlocksDto>>(url);

        return res?.Data;
    }

    // =========================
    // Public: list pages in a section
    // GET: api/contentpages/city/{cityId}/section/{section}
    // =========================
    public async Task<List<ContentPageDto>> GetSectionAsync(Guid cityId, string section)
    {
        var url =
            $"api/contentpages/city/{cityId}/section/{WebUtility.UrlEncode(section)}?culture={Culture()}";

        var res = await _http.GetFromJsonAsync<ApiResponse<IReadOnlyList<ContentPageDto>>>(url);

        return (res?.Data ?? Array.Empty<ContentPageDto>()).ToList();
    }

    // =========================
    // Admin: list all pages
    // GET: api/contentpages/admin/city/{cityId}
    // =========================
    public async Task<List<ContentPageDto>> AdminListAsync(Guid cityId)
    {
        var url = $"api/contentpages/admin/city/{cityId}?culture={Culture()}";

        var res = await _http.GetFromJsonAsync<ApiResponse<IReadOnlyList<ContentPageDto>>>(url);

        return (res?.Data ?? Array.Empty<ContentPageDto>()).ToList();
    }

    // =========================
    // Admin: get page for edit
    // GET: api/contentpages/admin/{id}
    // =========================
    public async Task<ContentPageUpsertDto?> AdminGetAsync(Guid id)
    {
        var res = await _http.GetFromJsonAsync<ApiResponse<ContentPageUpsertDto>>(
            $"api/contentpages/admin/{id}?culture={Culture()}");

        return res?.Data;
    }

    // =========================
    // Admin: create
    // POST: api/contentpages/admin
    // =========================
    public async Task<ApiResponse<object>> AdminCreateAsync(ContentPageUpsertDto dto)
    {
        var httpRes = await _http.PostAsJsonAsync("api/contentpages/admin", dto);
        var body = await httpRes.Content.ReadFromJsonAsync<ApiResponse<object>>();

        return body ?? new ApiResponse<object>
        {
            Success = httpRes.IsSuccessStatusCode,
            Message = httpRes.IsSuccessStatusCode ? "Created" : "Request failed"
        };
    }

    // =========================
    // Admin: update
    // PUT: api/contentpages/admin/{id}
    // =========================
    public async Task<ApiResponse<object>> AdminUpdateAsync(Guid id, ContentPageUpsertDto dto)
    {
        var httpRes = await _http.PutAsJsonAsync($"api/contentpages/admin/{id}", dto);
        var body = await httpRes.Content.ReadFromJsonAsync<ApiResponse<object>>();

        return body ?? new ApiResponse<object>
        {
            Success = httpRes.IsSuccessStatusCode,
            Message = httpRes.IsSuccessStatusCode ? "Updated" : "Request failed"
        };
    }

    // =========================
    // Admin: delete
    // DELETE: api/contentpages/admin/{id}
    // =========================
    public async Task<ApiResponse<object>> AdminDeleteAsync(Guid id)
    {
        var httpRes = await _http.DeleteAsync($"api/contentpages/admin/{id}");
        var body = await httpRes.Content.ReadFromJsonAsync<ApiResponse<object>>();

        return body ?? new ApiResponse<object>
        {
            Success = httpRes.IsSuccessStatusCode,
            Message = httpRes.IsSuccessStatusCode ? "Deleted" : "Request failed"
        };
    }
}
