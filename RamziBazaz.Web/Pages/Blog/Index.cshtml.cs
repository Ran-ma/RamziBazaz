using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Blog;

public class IndexModel : PageModel
{
    private readonly BlogApiService _blog;
    public List<BlogPostDto> Posts { get; set; } = [];

    [BindProperty(SupportsGet = true)] public string? Category { get; set; }
    [BindProperty(SupportsGet = true)] public string? Q { get; set; }

    public IndexModel(BlogApiService blog) => _blog = blog;

    public async Task OnGetAsync()
    {
        Posts = await _blog.ListAsync(Category, Q);
    }
}
