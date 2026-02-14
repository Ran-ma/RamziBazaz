using RamziBazaz.Core.Common;

namespace RamziBazaz.Core.Entities
{
    public class Hotel : BaseEntity
    {
        public Guid CityId { get; set; }

        public string Name { get; set; } = null!;
        public string Area { get; set; } = null!;

        public decimal PriceFrom { get; set; }
        public double Rating { get; set; }

        public bool HalalFriendly { get; set; }
        public string? ImageUrl { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string Address { get; set; } = null!;
        // Navigation
        public City City { get; set; } = null!;
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }

}
