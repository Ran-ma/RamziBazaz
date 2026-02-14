using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Admin.Hotels;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly HotelApiService _hotels;
    private readonly CityApiService _cities;

    public IndexModel(HotelApiService hotels, CityApiService cities)
    {
        _hotels = hotels;
        _cities = cities;
    }

    // ✅ Use DTOs (not Entities)
    public List<HotelDto> Hotels { get; private set; } = new();

    // If your CityApiService returns CityDto -> use CityDto here.
    // If it returns City entity today, you can keep it, but DTO is recommended.
    public List<CityDto> Cities { get; private set; } = new();

    [BindProperty(SupportsGet = true)]
    public Guid? CityId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Area { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool? HalalOnly { get; set; }

    public List<string> AreaOptions { get; private set; } = new();

    public async Task OnGetAsync()
    {
        // ✅ Cities
        Cities = (await _cities.GetCitiesAsync())
            .OrderBy(x => x.NameEn)
            .ToList();

        // ✅ Hotels
        IReadOnlyList<HotelDto> all;
        if (CityId.HasValue && CityId.Value != Guid.Empty)
            all = await _hotels.GetByCityIdAsync(CityId.Value);
        else
            all = await _hotels.GetAllAsync();

        // Area dropdown options
        AreaOptions = all
            .Where(h => !string.IsNullOrWhiteSpace(h.Area))
            .Select(h => h.Area!.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(x => x)
            .ToList();

        IEnumerable<HotelDto> q = all;

        if (!string.IsNullOrWhiteSpace(Area))
        {
            var a = Area.Trim();
            q = q.Where(h => !string.IsNullOrWhiteSpace(h.Area) &&
                             string.Equals(h.Area.Trim(), a, StringComparison.OrdinalIgnoreCase));
        }

        if (HalalOnly == true)
            q = q.Where(h => h.HalalFriendly);

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var s = Search.Trim();
            q = q.Where(h =>
                (!string.IsNullOrWhiteSpace(h.Name) && h.Name.Contains(s, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrWhiteSpace(h.Area) && h.Area.Contains(s, StringComparison.OrdinalIgnoreCase)));
        }

        Hotels = q.OrderBy(x => x.Name).ToList();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        var result = await _hotels.DeleteAsync(id);

        // Optional: if you want to show message
        // TempData["Message"] = result.Success ? "Deleted" : (result.Message ?? "Delete failed");

        return RedirectToPage();
    }
}
