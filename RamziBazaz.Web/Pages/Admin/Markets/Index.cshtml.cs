using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Admin.Markets;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly MarketApiService _markets;
    private readonly CityApiService _cities;

    public IndexModel(MarketApiService markets, CityApiService cities)
    {
        _markets = markets;
        _cities = cities;
    }

    public List<MarketDto> Markets { get; private set; } = [];
    public List<CityDto> Cities { get; private set; } = [];

    [BindProperty(SupportsGet = true)]
    public Guid? CityId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Category { get; set; }

    public List<string> CategoryOptions { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Cities = (await _cities.GetCitiesAsync())
            .OrderBy(x => x.NameEn)
            .ToList();

        // Load markets
        List<MarketDto> all;

        if (CityId.HasValue && CityId.Value != Guid.Empty)
            all = await _markets.GetByCityIdAsync(CityId.Value);
        else
            all = await _markets.GetAllAsync();

        CategoryOptions = all
            .Where(m => !string.IsNullOrWhiteSpace(m.Category))
            .Select(m => m.Category!.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(x => x)
            .ToList();

        IEnumerable<MarketDto> q = all;

        if (!string.IsNullOrWhiteSpace(Category))
        {
            q = q.Where(m =>
                !string.IsNullOrWhiteSpace(m.Category) &&
                string.Equals(m.Category.Trim(), Category.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var s = Search.Trim();
            q = q.Where(m =>
                (!string.IsNullOrWhiteSpace(m.Name) && m.Name.Contains(s, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrWhiteSpace(m.Address) && m.Address.Contains(s, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrWhiteSpace(m.Metro) && m.Metro.Contains(s, StringComparison.OrdinalIgnoreCase)));
        }

        Markets = q.OrderBy(x => x.Name).ToList();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        await _markets.DeleteAsync(id);
        return RedirectToPage();
    }
}
