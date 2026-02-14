using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Core.Entities;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Cities.CityDetails;

public class VisaModel : PageModel
{
    private readonly CityApiService _cityApi;
    private readonly ContentPageApiService _contentApi;
    private readonly ContentBlockApiService _blockApi;
    public VisaModel(CityApiService cityApi, ContentPageApiService contentApi, ContentBlockApiService blockApi)
    {
        _cityApi = cityApi;
        _contentApi = contentApi;
        _blockApi = blockApi;
    }

    public CityDto? City { get; set; }
    public ContentPageDto? Page { get; set; }
    public List<ContentBlockDto> Blocks { get; set; } = [];

    public async Task<IActionResult> OnGetAsync(string slug)
    {
        City = await _cityApi.GetCityBySlugAsync(slug);
        if (City == null) return NotFound();

        Page = await _contentApi.GetByCitySlugAsync(City.Id, "pretravel-visa");
        if (Page == null) return NotFound();

        Blocks = await _blockApi.GetForPageAsync(Page.Id);
        return Page();
    }

}
