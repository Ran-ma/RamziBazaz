using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Admin.ContentPages;

[Authorize(Roles = "Admin")]
public class CreateModel : PageModel
{
    private readonly CityApiService _cityApi;
    private readonly ContentPageApiService _contentApi;

    public CreateModel(CityApiService cityApi, ContentPageApiService contentApi)
    {
        _cityApi = cityApi;
        _contentApi = contentApi;
    }

    public List<CityDto> Cities { get; private set; } = [];

    [BindProperty(SupportsGet = true)]
    public Guid? CityId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Section { get; set; }

    [BindProperty]
    public ContentPageUpsertDto PageItem { get; set; } = new()
    {
        IsPublished = true,
        Section = "PreTravel",
        Slug = "pretravel-visa",
        SortOrder = 0
    };

    public async Task<IActionResult> OnGetAsync()
    {
        Cities = await _cityApi.GetCitiesAsync();

        if (CityId == null && Cities.Count > 0)
            CityId = Cities[0].Id;

        if (!string.IsNullOrWhiteSpace(Section))
            PageItem.Section = Section;

        if (CityId == null)
            return RedirectToPage("/Admin/ContentPages/Index");

        PageItem.CityId = CityId.Value;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Cities = await _cityApi.GetCitiesAsync();

        if (!ModelState.IsValid)
            return Page();

        var result = await _contentApi.AdminCreateAsync(PageItem);

        if (!result.Success)
        {
            ModelState.AddModelError("", result.Message ?? "API error: could not create content page.");
            return Page();
        }

        return RedirectToPage("/Admin/ContentPages/Index", new { CityId = PageItem.CityId });
    }
}
