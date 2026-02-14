using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Cities;

public class CitiesListModel : PageModel
{
    private readonly CityApiService _cities;

    public CitiesListModel(CityApiService cities)
    {
        _cities = cities;
    }

    public List<CityDto> Cities { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Cities = await _cities.GetCitiesAsync();
    }
}
