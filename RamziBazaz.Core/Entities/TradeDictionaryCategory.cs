using RamziBazaz.Core.Common;
using System.ComponentModel.DataAnnotations;

namespace RamziBazaz.Core.Entities;

public class TradeDictionaryCategory : BaseEntity
{
    [StringLength(100)]
    public string NameEn { get; set; } = "";

    [StringLength(100)]
    public string NameAr { get; set; } = "";

    [StringLength(100)]
    public string NameZh { get; set; } = "";

    // optional Kurdish
    [StringLength(100)]
    public string? NameKu { get; set; }

    public int SortOrder { get; set; } = 0;
    public bool IsActive { get; set; } = true;
}
