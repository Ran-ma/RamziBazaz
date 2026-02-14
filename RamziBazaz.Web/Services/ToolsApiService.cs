using System.Net.Http.Json;
using RamziBazaz.Core.DTOs;

namespace RamziBazaz.Web.Services;

public class ToolsApiService
{
    private readonly HttpClient _http;

    public ToolsApiService(IHttpClientFactory factory)
    {
        _http = factory.CreateClient("RamziApi");
    }

    public async Task<MoqCalcResultDto?> CalculateMoqAsync(MoqCalcRequestDto req)
    {
        var resp = await _http.PostAsJsonAsync("api/tools/moq", req);

        if (!resp.IsSuccessStatusCode)
        {
            var err = await resp.Content.ReadAsStringAsync();
            throw new Exception(err);
        }

        return await resp.Content.ReadFromJsonAsync<MoqCalcResultDto>();
    }

    public async Task<ProfitMarginResultDto?> CalculateProfitAsync(ProfitMarginRequestDto req)
    {
        var resp = await _http.PostAsJsonAsync("api/tools/profit", req);

        if (!resp.IsSuccessStatusCode)
        {
            var err = await resp.Content.ReadAsStringAsync();
            throw new Exception(err);
        }

        return await resp.Content.ReadFromJsonAsync<ProfitMarginResultDto>();
    }
}
