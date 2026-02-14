namespace RamziBazaz.Core.DTOs;

public class MoqCalcRequestDto
{
    public decimal UnitPrice { get; set; }          // price per unit
    public int MoqQuantity { get; set; }            // minimum order qty
    public decimal ShippingCost { get; set; }       // shipping estimate
    public decimal ExtraFeesPercent { get; set; }   // optional (0..100)
}

public class MoqCalcResultDto
{
    public decimal ProductCost { get; set; }
    public decimal ExtraFeesAmount { get; set; }
    public decimal TotalInvestment { get; set; }
    public decimal CostPerUnitAllIn { get; set; }
}
