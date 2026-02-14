using RamziBazaz.Core.Common;
using System.ComponentModel.DataAnnotations;

namespace RamziBazaz.Core.Entities;

public class TradeDictionaryTerm : BaseEntity
{
    public Guid CategoryId { get; set; }
    public TradeDictionaryCategory? Category { get; set; }

    // Term itself
    [StringLength(200)]
    public string TermEn { get; set; } = "";

    [StringLength(200)]
    public string TermAr { get; set; } = "";

    [StringLength(200)]
    public string TermZh { get; set; } = "";

    public string? TermKu { get; set; }

    // Definitions
    public string DefinitionEn { get; set; } = "";
    public string DefinitionAr { get; set; } = "";
    public string DefinitionZh { get; set; } = "";
    public string? DefinitionKu { get; set; }

    // Audio URL (optional now)
    public string? AudioEnUrl { get; set; }
    public string? AudioArUrl { get; set; }
    public string? AudioZhUrl { get; set; }
    public string? AudioKuUrl { get; set; }

    public int SortOrder { get; set; } = 0;
    public bool IsActive { get; set; } = true;
}
