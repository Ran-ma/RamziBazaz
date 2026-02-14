using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Core.Entities;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Admin.ContentPages;

[Authorize(Roles = "Admin")]
public class EditModel : PageModel
{
    private readonly CityApiService _cityApi;
    private readonly ContentPageApiService _contentApi;

    public EditModel(CityApiService cityApi, ContentPageApiService contentApi)
    {
        _cityApi = cityApi;
        _contentApi = contentApi;
    }

    public List<CityDto> Cities { get; set; } = [];

    [BindProperty(SupportsGet = true)]
    public Guid? CityId { get; set; }

    [BindProperty]
    public ContentPageUpsertDto PageItem { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        Cities = await _cityApi.GetCitiesAsync();

        var dto = await _contentApi.AdminGetAsync(id);
        if (dto == null) return NotFound();

        PageItem = dto;

        // keep cityId in query for back button
        CityId ??= PageItem.CityId;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(Guid id)
    {
        Cities = await _cityApi.GetCitiesAsync();

        if (!ModelState.IsValid)
            return Page();

        await _contentApi.AdminUpdateAsync(id, PageItem);
        return RedirectToPage("/Admin/ContentPages/Index", new { CityId = PageItem.CityId });
    }
}
