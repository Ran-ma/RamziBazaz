using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Admin.Blog;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly BlogApiService _blog;

    public IndexModel(BlogApiService blog) => _blog = blog;

    public List<BlogPostDto> Posts { get; set; } = [];

    [BindProperty(SupportsGet = true)] public string? Category { get; set; }
    [BindProperty(SupportsGet = true)] public string? Q { get; set; }

    public async Task OnGetAsync()
    {
        Posts = await _blog.AdminListAsync(Category, Q);
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        await _blog.DeleteAsync(id);
        return RedirectToPage();
    }
}
