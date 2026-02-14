using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Core.Enums;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Cities.CityDetails.Markets;

public class MarketDetailsModel : PageModel
{
    private readonly MarketApiService _markets;
    private readonly CityApiService _cities;
    private readonly ReviewApiService _reviews;
    private readonly UserApiService _users;
    private readonly EntityImageApiService _images;

    public MarketDetailsModel(
        MarketApiService markets,
        CityApiService cities,
        ReviewApiService reviews,
        UserApiService users,
        EntityImageApiService images)
    {
        _markets = markets;
        _cities = cities;
        _reviews = reviews;
        _users = users;
        _images = images;
    }

    public CityDto? City { get; private set; }
    public MarketDto? Market { get; private set; }

    public List<ReviewDto> Reviews { get; private set; } = [];
    public List<UserDto> Users { get; private set; } = [];
    //public List<EntityImageDto> Images { get; private set; } = [];
    public ApiResponse<IReadOnlyList<EntityImageDto>> Images { get; set; } = new ApiResponse<IReadOnlyList<EntityImageDto>>();

    // Form inputs
    [BindProperty]
    public Guid SelectedUserId { get; set; }

    [BindProperty]
    public int Rating { get; set; } = 5;

    [BindProperty]
    public string? Comment { get; set; }

    public async Task<IActionResult> OnGetAsync(string slug, Guid id)
    {
        City = await _cities.GetCityBySlugAsync(slug);
        if (City == null) return NotFound();

        Market = await _markets.GetByIdAsync(id);
        if (Market == null) return NotFound();

        if (Market.CityId != City.Id) return NotFound();

        Images = await _images.GetAsync(ReviewEntityType.Market, id);

        Reviews = await _reviews.GetByEntityAsync(ReviewEntityType.Market, id);
        Users = await _users.GetAllAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string slug, Guid id)
    {
        City = await _cities.GetCityBySlugAsync(slug);
        if (City == null) return NotFound();

        Market = await _markets.GetByIdAsync(id);
        if (Market == null) return NotFound();

        if (SelectedUserId == Guid.Empty)
            ModelState.AddModelError("", "Please select a user.");

        if (Rating < 1 || Rating > 5)
            ModelState.AddModelError("", "Rating must be between 1 and 5.");

        if (!ModelState.IsValid)
        {
            Images = await _images.GetAsync(ReviewEntityType.Market, id);
            Reviews = await _reviews.GetByEntityAsync(ReviewEntityType.Market, id);
            Users = await _users.GetAllAsync();
            return Page();
        }

        var dto = new ReviewDto
        {
            UserId = SelectedUserId,
            EntityType = ReviewEntityType.Market,
            EntityId = id,
            Rating = Rating,
            Comment = Comment
        };

        await _reviews.CreateAsync(dto);

        // PRG pattern
        return RedirectToPage(new { slug, id });
    }
}
