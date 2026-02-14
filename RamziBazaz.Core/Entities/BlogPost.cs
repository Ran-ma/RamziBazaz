using RamziBazaz.Core.Common;
using System.ComponentModel.DataAnnotations;

namespace RamziBazaz.Core.Entities;

public class BlogPost : BaseEntity // assuming your base Entity has Id, BusinessId?, IsDeleted, CreatedAt etc.
{
    [Required, StringLength(200)]
    public string Slug { get; set; } = "";

    [StringLength(80)]
    public string Category { get; set; } = "TradeNews"; // TradeNews | PolicyUpdates | TraderTips

    public bool IsPublished { get; set; } = false;
    public DateTime? PublishedAt { get; set; }

    // Multilingual
    [Required, StringLength(200)]
    public string TitleEn { get; set; } = "";
    [Required, StringLength(200)]
    public string TitleAr { get; set; } = "";
    [Required, StringLength(200)]
    public string TitleKu { get; set; } = "";

    [StringLength(500)]
    public string? ExcerptEn { get; set; }
    [StringLength(500)]
    public string? ExcerptAr { get; set; }
    [StringLength(500)]
    public string? ExcerptKu { get; set; }

    public string? ContentEn { get; set; }
    public string? ContentAr { get; set; }
    public string? ContentKu { get; set; }

    // Thumbnail
    public string? ThumbImageUrl { get; set; }

    // Sorting
    public int SortOrder { get; set; } = 0;
}
