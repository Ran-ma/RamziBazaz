using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RamziBazaz.Web.Pages.Tools;

public class ShippingCalculatorModel : PageModel
{
    public enum ShippingMethod
    {
        Air,
        Sea,
        Express
    }

    [BindProperty(SupportsGet = true)]
    public ShippingMethod Method { get; set; } = ShippingMethod.Air;

    // Air/Express inputs
    [BindProperty(SupportsGet = true)]
    public decimal? WeightKg { get; set; }

    [BindProperty(SupportsGet = true)]
    public decimal? LengthCm { get; set; }

    [BindProperty(SupportsGet = true)]
    public decimal? WidthCm { get; set; }

    [BindProperty(SupportsGet = true)]
    public decimal? HeightCm { get; set; }

    // Sea inputs (or optional for all)
    [BindProperty(SupportsGet = true)]
    public decimal? VolumeCbm { get; set; }

    // Rates
    [BindProperty(SupportsGet = true)]
    public decimal RatePerKg { get; set; } = 6m;

    [BindProperty(SupportsGet = true)]
    public decimal RatePerCbm { get; set; } = 120m;

    [BindProperty(SupportsGet = true)]
    public decimal ExtraFees { get; set; } = 0m;

    [BindProperty(SupportsGet = true)]
    public decimal InsurancePercent { get; set; } = 0m;

    // Result
    public bool Calculated { get; private set; }
    public decimal ChargeableWeightKg { get; private set; }
    public decimal DimWeightKg { get; private set; }
    public decimal BaseCost { get; private set; }
    public decimal InsuranceCost { get; private set; }
    public decimal TotalCost { get; private set; }

    // Settings (common dimensional divisors)
    private const decimal AirDimDivisor = 6000m;     // cm³ / 6000 => kg
    private const decimal ExpressDimDivisor = 5000m; // cm³ / 5000 => kg

    public void OnGet()
    {
        // Only calculate when user provided something meaningful
        if (!HasAnyInput()) return;

        Calculated = true;

        if (Method == ShippingMethod.Sea)
        {
            // Sea: cost based on CBM
            var cbm = VolumeCbm.GetValueOrDefault();
            if (cbm < 0) cbm = 0;

            BaseCost = cbm * RatePerCbm;
            InsuranceCost = BaseCost * (InsurancePercent / 100m);
            TotalCost = BaseCost + InsuranceCost + ExtraFees;

            // no weight calc for sea
            ChargeableWeightKg = 0;
            DimWeightKg = 0;
            return;
        }

        // Air/Express: chargeable weight = max(actual weight, dimensional weight)
        var actual = WeightKg.GetValueOrDefault();
        if (actual < 0) actual = 0;

        DimWeightKg = CalcDimWeightKg(Method);
        ChargeableWeightKg = Math.Max(actual, DimWeightKg);

        BaseCost = ChargeableWeightKg * RatePerKg;
        InsuranceCost = BaseCost * (InsurancePercent / 100m);
        TotalCost = BaseCost + InsuranceCost + ExtraFees;
    }

    private bool HasAnyInput()
    {
        return WeightKg.HasValue || VolumeCbm.HasValue ||
               (LengthCm.HasValue && WidthCm.HasValue && HeightCm.HasValue);
    }

    private decimal CalcDimWeightKg(ShippingMethod method)
    {
        if (!LengthCm.HasValue || !WidthCm.HasValue || !HeightCm.HasValue)
            return 0m;

        var l = LengthCm.Value;
        var w = WidthCm.Value;
        var h = HeightCm.Value;

        if (l <= 0 || w <= 0 || h <= 0) return 0m;

        var divisor = method == ShippingMethod.Express ? ExpressDimDivisor : AirDimDivisor;

        // (L*W*H)/divisor
        var dim = (l * w * h) / divisor;

        // round to 2 decimals for display
        return Math.Round(dim, 2, MidpointRounding.AwayFromZero);
    }
}
