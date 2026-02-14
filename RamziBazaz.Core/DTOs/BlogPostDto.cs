namespace RamziBazaz.Core.DTOs;

public class BlogPostDto
{
    public Guid Id { get; set; }
    public string Slug { get; set; } = "";
    public string Category { get; set; } = "";
    public bool IsPublished { get; set; }
    public DateTime? PublishedAt { get; set; }
    public string? ThumbImageUrl { get; set; }

    public string TitleEn { get; set; } = "";
    public string TitleAr { get; set; } = "";
    public string TitleKu { get; set; } = "";

    public string? ExcerptEn { get; set; }
    public string? ExcerptAr { get; set; }
    public string? ExcerptKu { get; set; }

    public string? ContentEn { get; set; }
    public string? ContentAr { get; set; }
    public string? ContentKu { get; set; }

    // ✅ API fills these based on culture
    public string? DisplayTitle { get; set; }
    public string? DisplayExcerpt { get; set; }
    public string? DisplayContent { get; set; }
    public int SortOrder { get; set; }
}
