using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Core.Entities;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Admin.Hotels;

[Authorize(Roles = "Admin")]
public class CreateModel : PageModel
{
    private readonly HotelApiService _hotels;
    private readonly CityApiService _cities;

    public CreateModel(HotelApiService hotels, CityApiService cities)
    {
        _hotels = hotels;
        _cities = cities;
    }

    [BindProperty]
    public HotelDto Hotel { get; set; } = new();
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

        if (Hotel.CityId == Guid.Empty)
            ModelState.AddModelError("", "City is required.");

        if (string.IsNullOrWhiteSpace(Hotel.Name))
            ModelState.AddModelError("", "Hotel name is required.");

        if (Hotel.Rating is < 1 or > 5)
            ModelState.AddModelError("", "Rating should be between 1 and 5.");

        if (!ModelState.IsValid) return Page();

        if (ImageFile != null)
        {
            var url = await _hotels.UploadImageAsync(ImageFile);
            Hotel.ImageUrl = url;
        }


        var ok = await _hotels.CreateAsync(Hotel);
        if (!ok)
        {
            ModelState.AddModelError("", "API error: could not create hotel.");
            return Page();
        }

        return RedirectToPage("Index");
    }
}
