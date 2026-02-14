using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Core.Enums;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Admin.Reviews;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly ReviewApiService _reviews;

    public IndexModel(ReviewApiService reviews)
    {
        _reviews = reviews;
    }

    public List<ReviewDto> Reviews { get; private set; } = [];

    [BindProperty(SupportsGet = true)]
    public ReviewEntityType? EntityType { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? Rating { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool? HiddenOnly { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; } // search in comment

    public async Task OnGetAsync()
    {
        var all = await _reviews.AdminGetAllAsync();
        IEnumerable<ReviewDto> q = all;

        if (EntityType.HasValue)
            q = q.Where(x => x.EntityType == EntityType.Value);

        if (Rating.HasValue)
            q = q.Where(x => x.Rating == Rating.Value);

        if (HiddenOnly == true)
            q = q.Where(x => x.IsHidden);

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var s = Search.Trim();
            q = q.Where(x => !string.IsNullOrWhiteSpace(x.Comment) &&
                             x.Comment.Contains(s, StringComparison.OrdinalIgnoreCase));
        }

        Reviews = q.OrderByDescending(x => x.CreatedAt).ToList();
    }

    public async Task<IActionResult> OnPostHideAsync(Guid id)
    {
        await _reviews.SetHiddenAsync(id, true);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostUnhideAsync(Guid id)
    {
        await _reviews.SetHiddenAsync(id, false);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        await _reviews.SoftDeleteAsync(id);
        return RedirectToPage();
    }
}
