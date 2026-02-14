using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Admin.Blog;

[Authorize(Roles = "Admin")]
public class EditModel : PageModel
{
    private readonly BlogApiService _blog;

    public EditModel(BlogApiService blog) => _blog = blog;

    [BindProperty]
    public BlogPostDto Post { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var dto = await _blog.AdminGetAsync(id);
        if (dto == null) return NotFound();

        Post = dto;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(Guid id)
    {
        if (!ModelState.IsValid) return Page();

        if (Post.IsPublished && Post.PublishedAt == null)
            Post.PublishedAt = DateTime.UtcNow;

        await _blog.UpdateAsync(id, Post);
        return RedirectToPage("/Admin/Blog/Index");
    }
}
