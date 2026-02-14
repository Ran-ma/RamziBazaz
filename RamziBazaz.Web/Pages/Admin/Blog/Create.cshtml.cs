using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Admin.Blog;

[Authorize(Roles = "Admin")]
public class CreateModel : PageModel
{
    private readonly BlogApiService _blog;

    public CreateModel(BlogApiService blog) => _blog = blog;

    [BindProperty]
    public BlogPostDto Post { get; set; } = new()
    {
        Category = "TradeNews",
        IsPublished = false
    };

    public void OnGet()
    {
        // defaults set above
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        // If publish checked and no date -> set now (server will also handle)
        if (Post.IsPublished && Post.PublishedAt == null)
            Post.PublishedAt = DateTime.UtcNow;

        await _blog.CreateAsync(Post);
        return RedirectToPage("/Admin/Blog/Index");
    }
}
