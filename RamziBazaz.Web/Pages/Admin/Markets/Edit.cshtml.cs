using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Core.Entities;
using RamziBazaz.Core.Enums;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Admin.Markets;

[Authorize(Roles = "Admin")]
public class EditModel : PageModel
{
    private readonly MarketApiService _markets;
    private readonly CityApiService _cities;
    private readonly EntityImageApiService _imagesApi;

    public EditModel(MarketApiService markets, CityApiService cities, EntityImageApiService imagesApi)
    {
        _markets = markets;
        _cities = cities;
        _imagesApi = imagesApi;
    }

    [BindProperty]
    public MarketDto Market { get; set; } = new();
    [BindProperty]
    public IFormFile? ImageFile { get; set; }
    [BindProperty]
    public bool RemoveImage { get; set; }
    public ApiResponse<IReadOnlyList<EntityImageDto>> Images { get; set; } =  new ApiResponse<IReadOnlyList<EntityImageDto>>();

    [BindProperty]
    public List<IFormFile> ImageFiles { get; set; } = [];

    public List<CityDto> Cities { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        Cities = (await _cities.GetCitiesAsync()).OrderBy(x => x.NameEn).ToList();

        var market = await _markets.GetByIdAsync(id);
        if (market == null) return NotFound();

        Images = await _imagesApi.GetAsync(ReviewEntityType.Market, id);

        Market = market;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(Guid id)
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


        // keep current image unless user asks to remove or uploads a new one
        if (RemoveImage)
        {
            Market.ImageUrl = null; // or "" depending on your DTO
        }
        if (ImageFile is { Length: > 0 })
        {
            var url = await _markets.UploadImageAsync(ImageFile);
            if (string.IsNullOrWhiteSpace(url))
            {
                ModelState.AddModelError("", "Image upload failed.");
                return Page();
            }
            Market.ImageUrl = url;
        }

        //if (ImageFile != null)
        //{
        //    if (!string.IsNullOrEmpty(Market.ImageUrl))
        //    {
        //        var oldPath = Path.Combine("wwwroot", Market.ImageUrl.TrimStart('/'));
        //        if (System.IO.File.Exists(oldPath))
        //            System.IO.File.Delete(oldPath);
        //    }

        //    var url = await _markets.UploadImageAsync(ImageFile);
        //    Market.ImageUrl = url;
        //}


        var ok = await _markets.UpdateAsync(id, Market);
        if (!ok)
        {
            ModelState.AddModelError("", "API error: could not update market.");
            return Page();
        }

        return RedirectToPage("Index");
    }

    public async Task<IActionResult> OnPostUploadImagesAsync(Guid id)
    {
        if (ImageFiles.Count > 0)
            await _imagesApi.UploadAsync(ReviewEntityType.Market, id, ImageFiles);

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostSetCoverAsync(Guid id, Guid imageId)
    {
        await _imagesApi.SetCoverAsync(ReviewEntityType.Market, id, imageId);
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostDeleteImageAsync(Guid id, Guid imageId)
    {
        await _imagesApi.DeleteAsync(imageId);
        return RedirectToPage(new { id });
    }
}
