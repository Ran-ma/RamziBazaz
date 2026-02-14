using System.ComponentModel.DataAnnotations;
using RamziBazaz.Core.Common;
using RamziBazaz.Core.Enums;

namespace RamziBazaz.Core.Entities;

public class ContentBlock : BaseEntity
{
    public Guid PageId { get; set; }
    public ContentPage? Page { get; set; }

    public ContentBlockType BlockType { get; set; }
    public int SortOrder { get; set; } = 0;
    public bool IsEnabled { get; set; } = true;

    // Optional title per block (multi-language)
    [StringLength(200)] public string? TitleEn { get; set; }
    [StringLength(200)] public string? TitleAr { get; set; }
    [StringLength(200)] public string? TitleKu { get; set; }

    // Block data stored as JSON per language (so you can translate rows/items)
    // For some blocks you can keep JSON same in all languages, but this gives flexibility.
    public string JsonEn { get; set; } = "{}";
    public string JsonAr { get; set; } = "{}";
    public string JsonKu { get; set; } = "{}";
}
