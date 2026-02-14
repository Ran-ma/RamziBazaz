using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Core.Enums;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Admin.ContentBlocks;

[Authorize(Roles = "Admin")]
public class CreateModel : PageModel
{
    private readonly ContentBlockApiService _blockApi;

    public CreateModel(ContentBlockApiService blockApi)
    {
        _blockApi = blockApi;
    }

    [BindProperty(SupportsGet = true)]
    public Guid PageId { get; set; }

    [BindProperty]
    public ContentBlockUpsertDto Block { get; set; } = new()
    {
        BlockType = ContentBlockType.Alert,
        SortOrder = 0,
        IsEnabled = true,
        JsonEn = "{ \"style\": \"warning\", \"text\": \"Bring passport copy.\" }",
        JsonAr = "{ \"style\": \"warning\", \"text\": \"أحضر نسخة من الجواز.\" }",
        JsonKu = "{ \"style\": \"warning\", \"text\": \"کۆپی پاسپۆرت بهێنە.\" }"
    };

    public IActionResult OnGet()
    {
        if (PageId == Guid.Empty) return BadRequest("pageId is required");
        Block.PageId = PageId;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (PageId == Guid.Empty) return BadRequest("pageId is required");
        Block.PageId = PageId;

        // Validate JSON (very important so renderer doesn't crash)
        if (!IsValidJson(Block.JsonEn)) ModelState.AddModelError("Block.JsonEn", "Invalid JSON (EN).");
        if (!IsValidJson(Block.JsonAr)) ModelState.AddModelError("Block.JsonAr", "Invalid JSON (AR).");
        if (!IsValidJson(Block.JsonKu)) ModelState.AddModelError("Block.JsonKu", "Invalid JSON (KU).");

        if (!ModelState.IsValid) return Page();

        await _blockApi.AdminCreateAsync(Block);
        return RedirectToPage("/Admin/ContentBlocks/Index", new { PageId });
    }

    private static bool IsValidJson(string json)
    {
        try { JsonDocument.Parse(json); return true; }
        catch { return false; }
    }
}
