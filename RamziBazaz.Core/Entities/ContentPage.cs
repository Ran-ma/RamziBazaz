using RamziBazaz.Core.Common;
using System.ComponentModel.DataAnnotations;

namespace RamziBazaz.Core.Entities;

public class ContentPage : BaseEntity
{
    public Guid CityId { get; set; }
    public string CityName { get; set; } = ""; // optional cached name

    // example: "pretravel-visa", "airport-arrival", "overview"
    [Required, StringLength(120)]
    public string Slug { get; set; } = "";

    // example: "PreTravel", "Airport", "Overview"
    [Required, StringLength(80)]
    public string Section { get; set; } = "";

    public int SortOrder { get; set; } = 0;
    public bool IsPublished { get; set; } = true;

    // Multilingual Title
    [Required, StringLength(200)] public string TitleAr { get; set; } = "";
    [Required, StringLength(200)] public string TitleEn { get; set; } = "";
    [Required, StringLength(200)] public string TitleKu { get; set; } = "";

    // Multilingual Content (HTML allowed)
    public string? BodyAr { get; set; }
    public string? BodyEn { get; set; }
    public string? BodyKu { get; set; }

    // Optional: SEO
    public string? SeoTitleAr { get; set; }
    public string? SeoTitleEn { get; set; }
    public string? SeoTitleKu { get; set; }
}
