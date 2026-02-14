using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Cities.CityDetails.Hotels;

public class HotelsListModel : PageModel
{
    private readonly HotelApiService _hotels;
    private readonly CityApiService _cities;

    public HotelsListModel(HotelApiService hotels, CityApiService cities)
    {
        _hotels = hotels;
        _cities = cities;
    }

    public CityDto? City { get; private set; }
    public List<HotelDto> Hotels { get; private set; } = [];

    // Filters
    [BindProperty(SupportsGet = true)]
    public string? Area { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool? HalalOnly { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public async Task<IActionResult> OnGetAsync(string slug)
    {
        // 1) load city by slug
        City = await _cities.GetCityBySlugAsync(slug);
        if (City == null) return NotFound();

        // 2) load hotels for this city
        IEnumerable<HotelDto> query = await _hotels.GetByCityIdAsync(City.Id);

        // 3) apply filters
        if (!string.IsNullOrWhiteSpace(Area))
        {
            var area = Area.Trim();
            query = query.Where(h =>
                !string.IsNullOrWhiteSpace(h.Area) &&
                h.Area.Contains(area, StringComparison.OrdinalIgnoreCase));
        }

        if (HalalOnly == true)
            query = query.Where(h => h.HalalFriendly);

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var s = Search.Trim();
            query = query.Where(h =>
                (!string.IsNullOrWhiteSpace(h.Name) && h.Name.Contains(s, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrWhiteSpace(h.Area) && h.Area.Contains(s, StringComparison.OrdinalIgnoreCase)));
        }

        Hotels = query
            .OrderByDescending(h => h.Rating)
            .ThenBy(h => h.Name)
            .ToList();

        return Page();
    }
}
