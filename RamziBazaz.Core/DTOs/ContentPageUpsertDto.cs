using System.ComponentModel.DataAnnotations;

namespace RamziBazaz.Core.DTOs;

public class ContentPageUpsertDto
{
    public Guid Id { get; set; }
    [Required] public Guid CityId { get; set; }

    [Required, StringLength(120)]
    public string Slug { get; set; } = "";

    [Required, StringLength(80)]
    public string Section { get; set; } = "";

    public int SortOrder { get; set; }
    public bool IsPublished { get; set; } = true;

    [Required, StringLength(200)] public string TitleAr { get; set; } = "";
    [Required, StringLength(200)] public string TitleEn { get; set; } = "";
    [Required, StringLength(200)] public string TitleKu { get; set; } = "";

    public string? BodyAr { get; set; }
    public string? BodyEn { get; set; }
    public string? BodyKu { get; set; }
}
