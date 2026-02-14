namespace RamziBazaz.Core.DTOs
{
    public class HotelDto
    {
        public Guid Id { get; set; }
        public Guid CityId { get; set; }

        public string Name { get; set; } = null!;
        public string Area { get; set; } = null!;

        public decimal PriceFrom { get; set; }
        public double Rating { get; set; }
        public bool HalalFriendly { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string Address { get; set; } = null!;
        public string? ImageUrl { get; set; }
    }

}
