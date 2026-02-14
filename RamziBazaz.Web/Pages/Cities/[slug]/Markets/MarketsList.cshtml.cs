using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Cities.CityDetails.Markets;

public class MarketsListModel : PageModel
{
    private readonly MarketApiService _markets;
    private readonly CityApiService _cities;

    public MarketsListModel(MarketApiService markets, CityApiService cities)
    {
        _markets = markets;
        _cities = cities;
    }

    public CityDto? City { get; private set; }
    public List<MarketDto> Markets { get; private set; } = [];

    // ✅ Querystring filters
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Category { get; set; }

    // For dropdown
    public List<string> CategoryOptions { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(string slug)
    {
        City = await _cities.GetCityBySlugAsync(slug);
        if (City == null) return NotFound();

        // Load markets for this city
        var allMarkets = await _markets.GetByCityIdAsync(City.Id);

        // Build category dropdown from existing data
        CategoryOptions = allMarkets
            .Where(m => !string.IsNullOrWhiteSpace(m.Category))
            .Select(m => m.Category!.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(x => x)
            .ToList();

        IEnumerable<MarketDto> query = allMarkets;

        // Apply Category filter
        if (!string.IsNullOrWhiteSpace(Category))
        {
            query = query.Where(m =>
                !string.IsNullOrWhiteSpace(m.Category) &&
                string.Equals(m.Category.Trim(), Category.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        // Apply Search filter
        if (!string.IsNullOrWhiteSpace(Search))
        {
            var s = Search.Trim();
            query = query.Where(m =>
                (!string.IsNullOrWhiteSpace(m.Name) && m.Name.Contains(s, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrWhiteSpace(m.Address) && m.Address.Contains(s, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrWhiteSpace(m.Metro) && m.Metro.Contains(s, StringComparison.OrdinalIgnoreCase)));
        }

        Markets = query
            .OrderBy(m => m.Name)
            .ToList();

        return Page();
    }
}
