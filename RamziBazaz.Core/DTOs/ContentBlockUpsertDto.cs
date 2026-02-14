using System.ComponentModel.DataAnnotations;
using RamziBazaz.Core.Enums;

namespace RamziBazaz.Core.DTOs;

public class ContentBlockUpsertDto
{
    public Guid Id { get; set; }
    [Required] public Guid PageId { get; set; }
    [Required] public ContentBlockType BlockType { get; set; }

    public int SortOrder { get; set; }
    public bool IsEnabled { get; set; } = true;

    public string? TitleEn { get; set; }
    public string? TitleAr { get; set; }
    public string? TitleKu { get; set; }

    [Required] public string JsonEn { get; set; } = "{}";
    [Required] public string JsonAr { get; set; } = "{}";
    [Required] public string JsonKu { get; set; } = "{}";
}
