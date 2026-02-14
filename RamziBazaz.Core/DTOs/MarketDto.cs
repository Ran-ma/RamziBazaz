namespace RamziBazaz.Core.DTOs
{
    public class MarketDto
    {
        public Guid Id { get; set; }
        public Guid CityId { get; set; }

        public string Name { get; set; } = null!;
        public string Category { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string? Metro { get; set; }
        public string? Description { get; set; }

        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string? ImageUrl { get; set; }
    }

}
