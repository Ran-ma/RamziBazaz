using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using System.Net.Http.Json;

namespace RamziBazaz.Web.Pages.Tools;

public class CustomsDutyCalculatorModel : PageModel
{
    private readonly HttpClient _http;
    public CustomsDutyCalculatorModel(IHttpClientFactory factory)
        => _http = factory.CreateClient("RamziApi");

    [BindProperty] public string CountryCode { get; set; } = "IQ";
    [BindProperty] public string ProductCategory { get; set; } = "Electronics";
    [BindProperty] public decimal ProductValue { get; set; }
    [BindProperty] public decimal ShippingCost { get; set; }

    public CustomsDutyResultDto? Result { get; set; }

    public async Task OnPostAsync()
    {
        var req = new CustomsDutyRequestDto
        {
            CountryCode = CountryCode,
            ProductCategory = ProductCategory,
            ProductValue = ProductValue,
            ShippingCost = ShippingCost
        };

        var resp = await _http.PostAsJsonAsync("api/customs/calculate", req);
        if (resp.IsSuccessStatusCode)
            Result = await resp.Content.ReadFromJsonAsync<CustomsDutyResultDto>();
        else
            ModelState.AddModelError("", await resp.Content.ReadAsStringAsync());
    }
}
