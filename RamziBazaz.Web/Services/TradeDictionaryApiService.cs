using System.Net.Http.Json;
using RamziBazaz.Core.DTOs;

namespace RamziBazaz.Web.Services;

public class TradeDictionaryApiService
{
    private readonly HttpClient _http;
    public TradeDictionaryApiService(IHttpClientFactory factory)
        => _http = factory.CreateClient("RamziApi");

    public async Task<List<TradeCategoryDto>> GetCategoriesAsync()
        => await _http.GetFromJsonAsync<List<TradeCategoryDto>>("api/tradedictionary/categories") ?? [];

    public async Task<PagedResultDto<TradeTermDto>> SearchAsync(Guid? categoryId, string? q, int page, int pageSize)
    {
        var url = $"api/tradedictionary/search?page={page}&pageSize={pageSize}&q={Uri.EscapeDataString(q ?? "")}";
        if (categoryId != null) url += $"&categoryId={categoryId}";

        return await _http.GetFromJsonAsync<PagedResultDto<TradeTermDto>>(url)
               ?? new PagedResultDto<TradeTermDto>();
    }
}
