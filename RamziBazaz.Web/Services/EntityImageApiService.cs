using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Core.Enums;

namespace RamziBazaz.Web.Services;

public class EntityImageApiService
{
    private readonly HttpClient _http;

    public EntityImageApiService(IHttpClientFactory factory)
    {
        _http = factory.CreateClient("RamziApi");
    }

    // GET: api/images/{type}/{entityId}
    public async Task<ApiResponse<IReadOnlyList<EntityImageDto>>> GetAsync(ReviewEntityType type, Guid entityId)
    {
       var result =   await _http.GetFromJsonAsync<ApiResponse<IReadOnlyList<EntityImageDto>>>($"api/images/{type}/{entityId}") ?? new ApiResponse<IReadOnlyList<EntityImageDto>>();
        return result;
    }

    // POST: api/images/{type}/{entityId}
    public async Task<bool> UploadAsync(ReviewEntityType type, Guid entityId, List<IFormFile> files)
    {
        if (files == null || files.Count == 0) return false;

        using var content = new MultipartFormDataContent();

        foreach (var f in files)
        {
            if (f == null || f.Length == 0) continue;

            // Dispose stream when request ends
            var streamContent = new StreamContent(f.OpenReadStream());
            content.Add(streamContent, "files", f.FileName);
        }

        var res = await _http.PostAsync($"api/images/{type}/{entityId}", content);
        return res.IsSuccessStatusCode;
    }

    // PUT: api/images/{type}/{entityId}/cover/{imageId}
    public async Task<bool> SetCoverAsync(ReviewEntityType type, Guid entityId, Guid imageId)
        => (await _http.PutAsync($"api/images/{type}/{entityId}/cover/{imageId}", new StringContent(""))).IsSuccessStatusCode;

    // DELETE: api/images/{imageId}
    public async Task<bool> DeleteAsync(Guid imageId)
        => (await _http.DeleteAsync($"api/images/{imageId}")).IsSuccessStatusCode;
}
