using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Web.Services;

namespace RamziBazaz.Web.Pages.Tools;

public class MoqCalculatorModel : PageModel
{
    private readonly ToolsApiService _tools;

    public MoqCalculatorModel(ToolsApiService tools)
    {
        _tools = tools;
    }

    [BindProperty] public decimal UnitPrice { get; set; }
    [BindProperty] public int MoqQuantity { get; set; }
    [BindProperty] public decimal ShippingCost { get; set; }
    [BindProperty] public decimal ExtraFeesPercent { get; set; }

    public MoqCalcResultDto? Result { get; set; }

    public void OnGet()
    {
        // defaults
        UnitPrice = 1.5m;
        MoqQuantity = 1000;
        ShippingCost = 120m;
        ExtraFeesPercent = 2m;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (MoqQuantity <= 0)
        {
            ModelState.AddModelError("", "MOQ Quantity must be greater than 0.");
            return Page();
        }

        try
        {
            var req = new MoqCalcRequestDto
            {
                UnitPrice = UnitPrice,
                MoqQuantity = MoqQuantity,
                ShippingCost = ShippingCost,
                ExtraFeesPercent = ExtraFeesPercent
            };

            Result = await _tools.CalculateMoqAsync(req);
            return Page();
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return Page();
        }
    }
}
