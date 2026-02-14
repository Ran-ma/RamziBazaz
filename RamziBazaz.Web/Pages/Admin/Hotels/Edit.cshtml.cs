using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Core.Entities;
using RamziBazaz.Core.Enums;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Admin.Hotels;

[Authorize(Roles = "Admin")]
public class EditModel : PageModel
{
    private readonly HotelApiService _hotels;
    private readonly CityApiService _cities;
    private readonly EntityImageApiService _imagesApi;

    public EditModel(HotelApiService hotels, CityApiService cities, EntityImageApiService imageAPi)
    {
        _hotels = hotels;
        _cities = cities;
        _imagesApi = imageAPi;
    }

    [BindProperty]
    public HotelDto Hotel { get; set; } = new();
    [BindProperty]
    public bool RemoveImage { get; set; }
    [BindProperty]
    public IFormFile? ImageFile { get; set; }
    //public List<EntityImageDto> Images { get; set; } = [];
    public ApiResponse<IReadOnlyList<EntityImageDto>> Images { get; set; } = new ApiResponse<IReadOnlyList<EntityImageDto>>();

    [BindProperty]
    public List<IFormFile> ImageFiles { get; set; } = [];
    public List<CityDto> Cities { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        Cities = (await _cities.GetCitiesAsync()).OrderBy(x => x.NameEn).ToList();
        Images = await _imagesApi.GetAsync(ReviewEntityType.Hotel, id);

        var dto = await _hotels.GetByIdAsync(id);
        if (dto == null) return NotFound();

        Hotel = dto;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(Guid id)
    {
        Cities = (await _cities.GetCitiesAsync()).OrderBy(x => x.NameEn).ToList();

        if (Hotel.CityId == Guid.Empty)
            ModelState.AddModelError("", "City is required.");

        if (string.IsNullOrWhiteSpace(Hotel.Name))
            ModelState.AddModelError("", "Hotel name is required.");

        if (Hotel.Rating is < 1 or > 5)
            ModelState.AddModelError("", "Rating should be between 1 and 5.");

        if (!ModelState.IsValid) return Page();

        //if (ImageFile != null)
        //{
        //    var url = await _hotels.UploadImageAsync(ImageFile);
        //    Hotel.ImageUrl = url;
        //}

        // keep current image unless user asks to remove or uploads a new one
        if (RemoveImage)
        {
            Hotel.ImageUrl = null; // or "" depending on your DTO
        }
        if (ImageFile is { Length: > 0 })
        {
            var url = await _hotels.UploadImageAsync(ImageFile);
            if (string.IsNullOrWhiteSpace(url))
            {
                ModelState.AddModelError("", "Image upload failed.");
                return Page();
            }
            Hotel.ImageUrl = url;
        }

        var ok = await _hotels.UpdateAsync(id, Hotel);
        if (!ok)
        {
            ModelState.AddModelError("", "API error: could not update hotel.");
            return Page();
        }

        return RedirectToPage("Index");
    }

    public async Task<IActionResult> OnPostUploadImagesAsync(Guid id)
    {
        if (ImageFiles.Count > 0)
            await _imagesApi.UploadAsync(ReviewEntityType.Hotel, id, ImageFiles);

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostSetCoverAsync(Guid id, Guid imageId)
    {
        await _imagesApi.SetCoverAsync(ReviewEntityType.Hotel, id, imageId);
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostDeleteImageAsync(Guid id, Guid imageId)
    {
        await _imagesApi.DeleteAsync(imageId);
        return RedirectToPage(new { id });
    }

}
