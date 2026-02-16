using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Core.Enums;
using RamziBazaz.Web.Data;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Cities.CityDetails.Hotels;

public class HotelDetailsModel : PageModel
{
    private readonly HotelApiService _hotels;
    private readonly CityApiService _cities;
    private readonly ReviewApiService _reviews;
    private readonly UserApiService _users;
    private readonly EntityImageApiService _images;
    private readonly SavedItemsService _saved;

    public HotelDetailsModel(
        HotelApiService hotels,
        CityApiService cities,
        ReviewApiService reviews,
        UserApiService users,
        EntityImageApiService images,
        SavedItemsService saved)
    {
        _hotels = hotels;
        _cities = cities;
        _reviews = reviews;
        _users = users;
        _images = images;
        _saved = saved;
    }

    public CityDto? City { get; private set; }
    public HotelDto? Hotel { get; private set; }

    //public List<EntityImageDto> Images { get; private set; } = [];
    public ApiResponse<IReadOnlyList<EntityImageDto>> Images { get; set; } =  new ApiResponse<IReadOnlyList<EntityImageDto>>();
    public List<ReviewDto> Reviews { get; private set; } = [];
    public List<ApplicationUser> Users { get; private set; } = [];

    // ✅ Form inputs
    [BindProperty]
    public Guid SelectedUserId { get; set; }

    [BindProperty]
    public int Rating { get; set; } = 5;

    [BindProperty]
    public string? Comment { get; set; }

    public bool IsSaved { get; set; }
    // -------------------------
    // GET: Show hotel + reviews
    // -------------------------
    public async Task<IActionResult> OnGetAsync(string slug, Guid id)
    {
        City = await _cities.GetCityBySlugAsync(slug);
        if (City == null) return NotFound();

        Hotel = await _hotels.GetByIdAsync(id);
        if (Hotel == null) return NotFound();

        // load Hotel...
        var userId = await _saved.GetUserIdAsync(User);
        if (!string.IsNullOrEmpty(userId))
            IsSaved = await _saved.IsSavedAsync(userId, "Hotel", Hotel.Id);

        // Safety: ensure hotel belongs to the city
        if (Hotel.CityId != City.Id) return NotFound();

        Images = await _images.GetAsync(ReviewEntityType.Hotel, id);

        Reviews = await _reviews.GetByEntityAsync(ReviewEntityType.Hotel, id);
        //Users = await _users.GetAllAsync();

      

        return Page();
    }

    // -------------------------
    // POST: Add review
    // -------------------------
    public async Task<IActionResult> OnPostAsync(string slug, Guid id)
    {
        City = await _cities.GetCityBySlugAsync(slug);
        if (City == null) return NotFound();

        Hotel = await _hotels.GetByIdAsync(id);
        if (Hotel == null) return NotFound();

        if (Hotel.CityId != City.Id) return NotFound();

        // Validation
        if (SelectedUserId == Guid.Empty)
            ModelState.AddModelError("", "Please select a user.");

        if (Rating < 1 || Rating > 5)
            ModelState.AddModelError("", "Rating must be between 1 and 5.");

        if (!ModelState.IsValid)
        {
            Images = await _images.GetAsync(ReviewEntityType.Hotel, id);
            Reviews = await _reviews.GetByEntityAsync(ReviewEntityType.Hotel, id);
            //Users = await _users.GetAllAsync();
            return Page();
        }

        var dto = new ReviewDto
        {
            UserId = SelectedUserId,
            EntityType = ReviewEntityType.Hotel,
            EntityId = id,
            Rating = Rating,
            Comment = Comment
        };

        await _reviews.CreateAsync(dto);

        // PRG pattern (prevents duplicate post on refresh)
        return RedirectToPage(new { slug, id });
    }

    public async Task<IActionResult> OnPostToggleSaveAsync(Guid id)
    {
        var userId = await _saved.GetUserIdAsync(User);
        if (string.IsNullOrEmpty(userId))
            return RedirectToPage("/Account/Login", new { returnUrl = Request.Path + Request.QueryString });

        var saved = await _saved.IsSavedAsync(userId, "Hotel", id);

        if (saved) await _saved.UnsaveAsync(userId, "Hotel", id);
        else await _saved.SaveAsync(userId, "Hotel", id);

        return Redirect(Request.Path + Request.QueryString);
    }
}
