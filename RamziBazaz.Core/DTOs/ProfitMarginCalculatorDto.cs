namespace RamziBazaz.Core.DTOs;

public class ProfitMarginRequestDto
{
    public decimal Cost { get; set; }              // product cost (your cost)
    public decimal SellingPrice { get; set; }      // selling price
    public decimal ShippingCost { get; set; }      // shipping / delivery cost
    public decimal FeesPercent { get; set; }       // platform/payment fees % (optional)
    public decimal TaxesPercent { get; set; }      // taxes % (optional)
    public decimal OtherCosts { get; set; }        // extra costs (optional)
}

public class ProfitMarginResultDto
{
    public decimal Revenue { get; set; }
    public decimal TotalCost { get; set; }
    public decimal FeesAmount { get; set; }
    public decimal TaxesAmount { get; set; }
    public decimal NetProfit { get; set; }
    public decimal MarginPercent { get; set; }
    public decimal MarkupPercent { get; set; }
}
