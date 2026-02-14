using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Blog;

public class DetailsModel : PageModel
{
    private readonly BlogApiService _blog;
    public BlogPostDto? Post { get; set; }

    public DetailsModel(BlogApiService blog) => _blog = blog;

    public async Task<IActionResult> OnGetAsync(string slug)
    {
        Post = await _blog.DetailsAsync(slug);
        return Post == null ? NotFound() : Page();
    }
}
