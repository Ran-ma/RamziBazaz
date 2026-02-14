using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RamziBazaz.Web.Pages.Cities.CityDetails;

public class ShippingModel : PageModel
{

    public string Slug { get; set; } = "";

    public void OnGet(string slug)
    {
        Slug = slug;
    }
}
