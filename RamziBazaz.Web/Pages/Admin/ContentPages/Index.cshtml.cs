using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Core.Entities;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Admin.ContentPages;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly CityApiService _cityApi;
    private readonly ContentPageApiService _contentApi;

    public IndexModel(CityApiService cityApi, ContentPageApiService contentApi)
    {
        _cityApi = cityApi;
        _contentApi = contentApi;
    }

    public List<CityDto> Cities { get; set; } = [];
    public List<ContentPageDto> Pages { get; set; } = [];

    // ✅ Filters
    [BindProperty(SupportsGet = true)] public Guid? CityId { get; set; }
    [BindProperty(SupportsGet = true)] public string? Section { get; set; }

    // ✅ Define allowed sections (matches PDF)
    public static readonly string[] Sections = new[]
    {
        "Overview",
        "PreTravel",
        "Airport",
        "Transportation",
        "CantonFair",
        "Markets",
        "Hotels",
        "Shipping"
    };

    public async Task<IActionResult> OnGetAsync()
    {
        Cities = await _cityApi.GetCitiesAsync();
        if (Cities.Count == 0) return Page();

        CityId ??= Cities[0].Id;
        Section ??= "Overview";

        // ensure section is valid
        if (!Sections.Contains(Section))
            Section = "Overview";

        Pages = await _contentApi.AdminListBySectionAsync(CityId.Value, Section);
        return Page();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id, Guid cityId, string section)
    {
        await _contentApi.AdminDeleteAsync(id);
        return RedirectToPage(new { CityId = cityId, Section = section });
    }
}
