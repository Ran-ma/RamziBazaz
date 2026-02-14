using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Admin.ContentBlocks;

[Authorize(Roles = "Admin")]
public class EditModel : PageModel
{
    private readonly ContentBlockApiService _blockApi;

    public EditModel(ContentBlockApiService blockApi)
    {
        _blockApi = blockApi;
    }

    [BindProperty(SupportsGet = true)]
    public Guid PageId { get; set; }

    [BindProperty]
    public ContentBlockUpsertDto Block { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        if (PageId == Guid.Empty) return BadRequest("pageId is required");

        var dto = await _blockApi.AdminGetAsync(id);
        if (dto == null) return NotFound();

        Block = dto;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(Guid id)
    {
        if (PageId == Guid.Empty) return BadRequest("pageId is required");

        if (!IsValidJson(Block.JsonEn)) ModelState.AddModelError("Block.JsonEn", "Invalid JSON (EN).");
        if (!IsValidJson(Block.JsonAr)) ModelState.AddModelError("Block.JsonAr", "Invalid JSON (AR).");
        if (!IsValidJson(Block.JsonKu)) ModelState.AddModelError("Block.JsonKu", "Invalid JSON (KU).");

        if (!ModelState.IsValid) return Page();

        Block.PageId = PageId;
        await _blockApi.AdminUpdateAsync(id, Block);
        return RedirectToPage("/Admin/ContentBlocks/Index", new { PageId });
    }

    private static bool IsValidJson(string json)
    {
        try { JsonDocument.Parse(json); return true; }
        catch { return false; }
    }
}
