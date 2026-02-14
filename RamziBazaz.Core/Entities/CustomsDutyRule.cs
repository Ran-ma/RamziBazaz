using RamziBazaz.Core.Common;
using System.ComponentModel.DataAnnotations;

namespace RamziBazaz.Core.Entities;

public class CustomsDutyRule : BaseEntity
{
    [StringLength(2)]
    public string CountryCode { get; set; } = "IQ"; // ISO2: IQ, AE, SA...

    [StringLength(50)]
    public string ProductCategory { get; set; } = ""; // "Electronics", "Clothing"...

    // percentages: 5 = 5%
    public decimal DutyPercent { get; set; }
    public decimal VatPercent { get; set; }
    public decimal OtherFeesPercent { get; set; }

    public bool IsActive { get; set; } = true;
}
