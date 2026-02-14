using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Tools;

public class ProfitMarginCalculatorModel : PageModel
{
    private readonly ToolsApiService _tools;

    public ProfitMarginCalculatorModel(ToolsApiService tools)
    {
        _tools = tools;
    }

    [BindProperty] public decimal Cost { get; set; }
    [BindProperty] public decimal SellingPrice { get; set; }
    [BindProperty] public decimal ShippingCost { get; set; }
    [BindProperty] public decimal FeesPercent { get; set; }
    [BindProperty] public decimal TaxesPercent { get; set; }
    [BindProperty] public decimal OtherCosts { get; set; }

    public ProfitMarginResultDto? Result { get; set; }

    public void OnGet()
    {
        // defaults
        Cost = 40m;
        SellingPrice = 70m;
        ShippingCost = 5m;
        FeesPercent = 2.5m;
        TaxesPercent = 0m;
        OtherCosts = 3m;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (SellingPrice <= 0)
        {
            ModelState.AddModelError("", "Selling Price must be greater than 0.");
            return Page();
        }

        try
        {
            var req = new ProfitMarginRequestDto
            {
                Cost = Cost,
                SellingPrice = SellingPrice,
                ShippingCost = ShippingCost,
                FeesPercent = FeesPercent,
                TaxesPercent = TaxesPercent,
                OtherCosts = OtherCosts
            };

            Result = await _tools.CalculateProfitAsync(req);
            return Page();
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return Page();
        }
    }
}
