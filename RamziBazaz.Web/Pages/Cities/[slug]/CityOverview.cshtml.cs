using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Core.Entities;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Cities.CityDetails;

public class CityOverviewModel : PageModel
{
    private readonly CityApiService _cityApi;

    public CityOverviewModel(CityApiService cityApi)
    {
        _cityApi = cityApi;
    }

    public CityDto? City { get; set; }

    public async Task<IActionResult> OnGetAsync(string slug)
    {
        City = await _cityApi.GetCityBySlugAsync(slug);

        if (City == null)
            return NotFound();

        return Page();
    }
}
