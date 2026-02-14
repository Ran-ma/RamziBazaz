using RamziBazaz.Core.Common;

namespace RamziBazaz.Core.Entities
{
    public class City : BaseEntity
    {
        public string Slug { get; set; } = null!;   // guangzhou
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;
        public string? NameKu { get; set; }

        public string? Description { get; set; }

        // Navigation
        public ICollection<Market> Markets { get; set; } = new List<Market>();
        public ICollection<Hotel> Hotels { get; set; } = new List<Hotel>();
    }

}
