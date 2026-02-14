using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Resources;

public class TradeDictionaryModel : PageModel
{
    private readonly TradeDictionaryApiService _api;
    public TradeDictionaryModel(TradeDictionaryApiService api) => _api = api;

    public List<TradeCategoryDto> Categories { get; set; } = [];
    public PagedResultDto<TradeTermDto>? Result { get; set; }

    [BindProperty(SupportsGet = true)] public Guid? CategoryId { get; set; }
    [BindProperty(SupportsGet = true)] public string? Q { get; set; }
    [BindProperty(SupportsGet = true)] public int Page { get; set; } = 1;
    [BindProperty(SupportsGet = true)] public int PageSize { get; set; } = 20;

    public async Task OnGetAsync()
    {
        Categories = await _api.GetCategoriesAsync();
        Result = await _api.SearchAsync(CategoryId, Q, Page, PageSize);
    }
}
