namespace RamziBazaz.Core.DTOs
{
    public class CityDto
    {
        public Guid Id { get; set; }
        public string Slug { get; set; } = null!;
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;
        public string? NameKu { get; set; }
        public string? Description { get; set; }
    }
}
