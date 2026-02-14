using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Admin.Cities;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly CityApiService _cities;

    public IndexModel(CityApiService cities)
    {
        _cities = cities;
    }

    public List<CityDto> Cities { get; private set; } = [];

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public async Task OnGetAsync()
    {
        var all = await _cities.GetCitiesAsync();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var s = Search.Trim();

            all = all.Where(c =>
                    (!string.IsNullOrWhiteSpace(c.NameEn) && c.NameEn.Contains(s, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrWhiteSpace(c.NameAr) && c.NameAr.Contains(s, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrWhiteSpace(c.NameKu) && c.NameKu.Contains(s, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrWhiteSpace(c.Slug) && c.Slug.Contains(s, StringComparison.OrdinalIgnoreCase))
                )
                .ToList();
        }

        Cities = all.OrderBy(c => c.NameEn).ToList();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        var result = await _cities.SoftDeleteCityAsync(id);

        if (!result.Success)
        {
            TempData["Error"] = result.Message ?? "Delete failed.";
        }

        return RedirectToPage();
    }
}
