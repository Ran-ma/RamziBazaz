using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Core.Entities;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Admin.Markets;

[Authorize(Roles = "Admin")]
public class CreateModel : PageModel
{
    private readonly MarketApiService _markets;
    private readonly CityApiService _cities;

    public CreateModel(MarketApiService markets, CityApiService cities)
    {
        _markets = markets;
        _cities = cities;
    }

    [BindProperty]
    public MarketDto Market { get; set; } = new();
    [BindProperty]
    public IFormFile? ImageFile { get; set; }

    public List<CityDto> Cities { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Cities = (await _cities.GetCitiesAsync()).OrderBy(x => x.NameEn).ToList();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Cities = (await _cities.GetCitiesAsync()).OrderBy(x => x.NameEn).ToList();

        if (Market.CityId == Guid.Empty)
            ModelState.AddModelError("", "City is required.");

        if (string.IsNullOrWhiteSpace(Market.Name))
            ModelState.AddModelError("", "Market name is required.");

        if (string.IsNullOrWhiteSpace(Market.Category))
            ModelState.AddModelError("", "Market category is required.");

        if (Market.Longitude == 0)
            ModelState.AddModelError("", "Market Longitude is required.");

        if (Market.Latitude == 0)
            ModelState.AddModelError("", "Market Latitude is required.");

        if (!ModelState.IsValid) return Page();

        if (ImageFile != null)
        {
            var url = await _markets.UploadImageAsync(ImageFile);
            Market.ImageUrl = url;
        }

        var ok = await _markets.CreateAsync(Market);
        if (!ok)
        {
            ModelState.AddModelError("", "API error: could not create market.");
            return Page();
        }

        return RedirectToPage("Index");
    }
}
