using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Admin.ContentBlocks;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly ContentBlockApiService _blockApi;
    private readonly ContentPageApiService _pageApi;

    public IndexModel(ContentBlockApiService blockApi, ContentPageApiService pageApi)
    {
        _blockApi = blockApi;
        _pageApi = pageApi;
    }

    [BindProperty(SupportsGet = true)]
    public Guid PageId { get; set; }

    public ContentPageUpsertDto? PageInfo { get; set; }
    public List<ContentBlockDto> Blocks { get; set; } = [];

    public async Task<IActionResult> OnGetAsync()
    {
        if (PageId == Guid.Empty) return BadRequest("pageId is required");

        // Optional: show page title/slug
        PageInfo = await _pageApi.AdminGetAsync(PageId);

        Blocks = await _blockApi.AdminGetForPageAsync(PageId);
        Blocks = Blocks.OrderBy(x => x.SortOrder).ToList();

        return Page();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        await _blockApi.AdminDeleteAsync(id);
        return RedirectToPage(new { PageId });
    }

    // Move Up / Down uses SortOrder swapping
    public async Task<IActionResult> OnPostMoveAsync(Guid id, string dir)
    {
        var list = await _blockApi.AdminGetForPageAsync(PageId);
        var ordered = list.OrderBy(x => x.SortOrder).ToList();

        var index = ordered.FindIndex(x => x.Id == id);
        if (index < 0) return RedirectToPage(new { PageId });

        int swapIndex = dir == "up" ? index - 1 : index + 1;
        if (swapIndex < 0 || swapIndex >= ordered.Count) return RedirectToPage(new { PageId });

        // Swap sort order
        var a = ordered[index];
        var b = ordered[swapIndex];

        int temp = a.SortOrder;
        a.SortOrder = b.SortOrder;
        b.SortOrder = temp;

        // We need update in API (AdminUpdate requires UpsertDto),
        // so we fetch full upsert for each and update sort order only.
        var aUp = await _blockApi.AdminGetAsync(a.Id);
        var bUp = await _blockApi.AdminGetAsync(b.Id);

        if (aUp != null)
        {
            aUp.SortOrder = a.SortOrder;
            await _blockApi.AdminUpdateAsync(a.Id, aUp);
        }

        if (bUp != null)
        {
            bUp.SortOrder = b.SortOrder;
            await _blockApi.AdminUpdateAsync(b.Id, bUp);
        }

        return RedirectToPage(new { PageId });
    }
}
