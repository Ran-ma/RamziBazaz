namespace RamziBazaz.Core.DTOs;

public class ContentPageDto
{
    public Guid Id { get; set; }
    public Guid CityId { get; set; }
    public string Slug { get; set; } = "";
    public string Section { get; set; } = "";
    public int SortOrder { get; set; }
    public bool IsPublished { get; set; }

    public string TitleAr { get; set; } = "";
    public string TitleEn { get; set; } = "";
    public string TitleKu { get; set; } = "";

    public string? BodyAr { get; set; }
    public string? BodyEn { get; set; }
    public string? BodyKu { get; set; }

    // ✅ API fills these using culture
    public string? DisplayTitle { get; set; }
    public string? DisplayBody { get; set; }
}
