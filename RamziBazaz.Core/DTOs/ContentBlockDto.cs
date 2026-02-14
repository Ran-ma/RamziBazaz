using RamziBazaz.Core.Enums;

namespace RamziBazaz.Core.DTOs;

public class ContentBlockDto
{
    public Guid Id { get; set; }
    public Guid PageId { get; set; }
    public ContentBlockType BlockType { get; set; }
    public int SortOrder { get; set; }
    public bool IsEnabled { get; set; }

    public string? TitleEn { get; set; }
    public string? TitleAr { get; set; }
    public string? TitleKu { get; set; }

    // API fills these based on culture:
    public string? DisplayTitle { get; set; }
    public string DisplayJson { get; set; } = "{}";
}
