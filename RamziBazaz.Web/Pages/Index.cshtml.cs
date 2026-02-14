using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly IStringLocalizer<SharedResource> _localizer;

        private readonly BlogApiService _blog;
        [BindProperty(SupportsGet = true)] 
        public List<BlogPostDto> Latest { get; set; } = [];


        public IndexModel(ILogger<IndexModel> logger, IStringLocalizer<SharedResource> localizer, BlogApiService blog)
        {
            _logger = logger;
            _localizer = localizer;
            _blog = blog;
        }

        public async void OnGetAsync()
        {
            // Optional global defaults
            //ViewData["dir"] = "rtl";
            //ViewData["lang"] = "ar";
            Latest = await _blog.LatestAsync(4);

        }
    }
}
