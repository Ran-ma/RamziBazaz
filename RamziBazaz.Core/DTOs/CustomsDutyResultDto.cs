namespace RamziBazaz.Core.DTOs;

public class CustomsDutyResultDto
{
    public decimal TaxableBase { get; set; }
    public decimal DutyAmount { get; set; }
    public decimal VatAmount { get; set; }
    public decimal OtherFeesAmount { get; set; }
    public decimal TotalTaxes { get; set; }
    public decimal GrandTotal { get; set; }
}
