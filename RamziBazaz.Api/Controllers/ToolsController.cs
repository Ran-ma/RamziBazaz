using Microsoft.AspNetCore.Mvc;
using RamziBazaz.Core.DTOs;

namespace RamziBazaz.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ToolsController : ControllerBase
{
    [HttpPost("moq")]
    public IActionResult Moq([FromBody] MoqCalcRequestDto req)
    {
        if (req.MoqQuantity <= 0)
            return BadRequest("MOQ Quantity must be > 0");

        if (req.UnitPrice < 0 || req.ShippingCost < 0 || req.ExtraFeesPercent < 0)
            return BadRequest("Values cannot be negative.");

        var productCost = req.UnitPrice * req.MoqQuantity;
        var extraFeesAmount = productCost * (req.ExtraFeesPercent / 100m);
        var totalInvestment = productCost + req.ShippingCost + extraFeesAmount;

        var allInPerUnit = totalInvestment / req.MoqQuantity;

        var result = new MoqCalcResultDto
        {
            ProductCost = productCost,
            ExtraFeesAmount = extraFeesAmount,
            TotalInvestment = totalInvestment,
            CostPerUnitAllIn = allInPerUnit
        };

        return Ok(result);
    }

    [HttpPost("profit")]
    public IActionResult Profit([FromBody] ProfitMarginRequestDto req)
    {
        if (req.SellingPrice <= 0)
            return BadRequest("SellingPrice must be > 0");

        if (req.Cost < 0 || req.ShippingCost < 0 || req.OtherCosts < 0 ||
            req.FeesPercent < 0 || req.TaxesPercent < 0)
            return BadRequest("Values cannot be negative.");

        decimal pct(decimal p) => p / 100m;

        var revenue = req.SellingPrice;

        // Fees + taxes are often % of revenue (selling price)
        var feesAmount = revenue * pct(req.FeesPercent);
        var taxesAmount = revenue * pct(req.TaxesPercent);

        var totalCost = req.Cost + req.ShippingCost + req.OtherCosts + feesAmount + taxesAmount;
        var netProfit = revenue - totalCost;

        var marginPercent = revenue == 0 ? 0 : (netProfit / revenue) * 100m; // Profit / Revenue
        var markupPercent = req.Cost == 0 ? 0 : (netProfit / req.Cost) * 100m; // Profit / Cost

        var result = new ProfitMarginResultDto
        {
            Revenue = revenue,
            TotalCost = totalCost,
            FeesAmount = feesAmount,
            TaxesAmount = taxesAmount,
            NetProfit = netProfit,
            MarginPercent = marginPercent,
            MarkupPercent = markupPercent
        };

        return Ok(result);
    }
}
