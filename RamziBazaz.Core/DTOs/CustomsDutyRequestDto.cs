namespace RamziBazaz.Core.DTOs;

public class CustomsDutyRequestDto
{
    public string CountryCode { get; set; } = "IQ";
    public string ProductCategory { get; set; } = "";
    public decimal ProductValue { get; set; } // in chosen currency
    public decimal ShippingCost { get; set; }
}
