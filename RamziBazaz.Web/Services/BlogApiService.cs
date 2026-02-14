using RamziBazaz.Core.DTOs;
using System.Globalization;
using System.Net.Http.Json;

namespace RamziBazaz.Web.Services;

public class BlogApiService
{
    private readonly HttpClient _http;

    public BlogApiService(IHttpClientFactory factory)
        => _http = factory.CreateClient("RamziApi");

    private static string Culture()
        => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName; // en/ar/ku

    // =========================
    // Admin: list (published + draft)
    // GET: api/blog/admin
    // =========================
    public async Task<List<BlogPostDto>> AdminListAsync(string? category, string? q, int page = 1, int pageSize = 50)
    {
        var url = $"api/blog/admin?category={Uri.EscapeDataString(category ?? "")}&q={Uri.EscapeDataString(q ?? "")}&page={page}&pageSize={pageSize}";

        var res = await _http.GetFromJsonAsync<ApiResponse<IReadOnlyList<BlogPostDto>>>(url);

        var list = res?.Data ?? Array.Empty<BlogPostDto>();

        return list
            .OrderByDescending(x => x.PublishedAt)
            .ToList();
    }

    // =========================
    // Admin: get by id
    // GET: api/blog/admin/{id}
    // =========================
    public async Task<BlogPostDto?> AdminGetAsync(Guid id)
    {
        var res = await _http.GetFromJsonAsync<ApiResponse<BlogPostDto>>($"api/blog/admin/{id}");
        return res?.Data;
    }

    // =========================
    // Public: latest
    // GET: api/blog/latest?take=4
    // =========================
    public async Task<List<BlogPostDto>> LatestAsync(int take = 4)
    {
        var res = await _http.GetFromJsonAsync<ApiResponse<IReadOnlyList<BlogPostDto>>>($"api/blog/latest?take={take}");
        return (res?.Data ?? Array.Empty<BlogPostDto>()).ToList();
    }

    // =========================
    // Public: list
    // GET: api/blog?category=..&q=..&page=..&pageSize=..
    // =========================
    public async Task<List<BlogPostDto>> ListAsync(string? category, string? q, int page = 1, int pageSize = 12)
    {
        var url = $"api/blog?category={Uri.EscapeDataString(category ?? "")}&q={Uri.EscapeDataString(q ?? "")}&page={page}&pageSize={pageSize}";

        var res = await _http.GetFromJsonAsync<ApiResponse<IReadOnlyList<BlogPostDto>>>(url);

        return (res?.Data ?? Array.Empty<BlogPostDto>()).ToList();
    }

    // =========================
    // Public: details by slug
    // GET: api/blog/{slug}
    // =========================
    public async Task<BlogPostDto?> DetailsAsync(string slug)
    {
        var res = await _http.GetFromJsonAsync<ApiResponse<BlogPostDto>>($"api/blog/{Uri.EscapeDataString(slug)}");
        return res?.Data;
    }

    // =========================
    // Admin: create
    // POST: api/blog
    // =========================
    public async Task<ApiResponse<object>> CreateAsync(BlogPostDto dto)
    {
        var httpRes = await _http.PostAsJsonAsync("api/blog", dto);

        // If API returns ApiResponse in body, read it
        var body = await httpRes.Content.ReadFromJsonAsync<ApiResponse<object>>();

        // If body is null (rare), still return something
        return body ?? new ApiResponse<object>
        {
            Success = httpRes.IsSuccessStatusCode,
            Message = httpRes.IsSuccessStatusCode ? "Created" : "Request failed"
        };
    }

    // =========================
    // Admin: update
    // PUT: api/blog/{id}
    // =========================
    public async Task<ApiResponse<object>> UpdateAsync(Guid id, BlogPostDto dto)
    {
        var httpRes = await _http.PutAsJsonAsync($"api/blog/{id}", dto);

        var body = await httpRes.Content.ReadFromJsonAsync<ApiResponse<object>>();

        return body ?? new ApiResponse<object>
        {
            Success = httpRes.IsSuccessStatusCode,
            Message = httpRes.IsSuccessStatusCode ? "Updated" : "Request failed"
        };
    }

    // =========================
    // Admin: delete
    // DELETE: api/blog/{id}
    // =========================
    public async Task<ApiResponse<object>> DeleteAsync(Guid id)
    {
        var httpRes = await _http.DeleteAsync($"api/blog/{id}");

        var body = await httpRes.Content.ReadFromJsonAsync<ApiResponse<object>>();

        return body ?? new ApiResponse<object>
        {
            Success = httpRes.IsSuccessStatusCode,
            Message = httpRes.IsSuccessStatusCode ? "Deleted" : "Request failed"
        };
    }
}
