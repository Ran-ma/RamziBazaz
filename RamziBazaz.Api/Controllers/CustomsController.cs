using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Infrastructure.Data;

[ApiController]
[Route("api/[controller]")]
public class CustomsController : ControllerBase
{
    private readonly AppDbContext _db;

    public CustomsController(AppDbContext db) => _db = db;

    [HttpPost("calculate")]
    public async Task<IActionResult> Calculate([FromBody] CustomsDutyRequestDto req)
    {
        var cc = (req.CountryCode ?? "IQ").ToUpperInvariant();
        var cat = (req.ProductCategory ?? "").Trim();

        var rule = await _db.CustomsDutyRules
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.IsActive && x.CountryCode == cc && x.ProductCategory == cat)
            .FirstOrDefaultAsync();

        if (rule == null)
            return NotFound($"No duty rule found for {cc} / {cat}");

        // Tax base usually: product + shipping (simplified; can be per-country later)
        var taxable = req.ProductValue + req.ShippingCost;

        decimal pct(decimal p) => p / 100m;

        var duty = taxable * pct(rule.DutyPercent);
        var vat = (taxable + duty) * pct(rule.VatPercent); // VAT often applied on (value+shipping+duty)
        var other = taxable * pct(rule.OtherFeesPercent);

        var totalTaxes = duty + vat + other;
        var grandTotal = taxable + totalTaxes;

        var result = new CustomsDutyResultDto
        {
            TaxableBase = taxable,
            DutyAmount = duty,
            VatAmount = vat,
            OtherFeesAmount = other,
            TotalTaxes = totalTaxes,
            GrandTotal = grandTotal
        };

        return Ok(result);
    }
}
