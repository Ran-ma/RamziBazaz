using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Admin.Cities;

[Authorize(Roles = "Admin")]
public class EditModel : PageModel
{
    private readonly CityApiService _cities;

    public EditModel(CityApiService cities)
    {
        _cities = cities;
    }

    [BindProperty]
    public CityDto City { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var city = await _cities.GetCityByIdAsync(id);
        if (city == null) return NotFound();

        City = city;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(Guid id)
    {
        if (string.IsNullOrWhiteSpace(City.NameEn))
            ModelState.AddModelError("", "Name (EN) is required.");

        if (string.IsNullOrWhiteSpace(City.Slug))
            ModelState.AddModelError("", "Slug is required.");

        if (!ModelState.IsValid) return Page();

        var result = await _cities.UpdateCityAsync(id, City);

        if (!result.Success)
        {
            ModelState.AddModelError("", result.Message ?? "API error: could not update city.");
            return Page();
        }

        return RedirectToPage("Index");
    }
}
