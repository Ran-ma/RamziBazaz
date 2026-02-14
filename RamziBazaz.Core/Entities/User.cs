using RamziBazaz.Core.Common;
using RamziBazaz.Core.Enums;

namespace RamziBazaz.Core.Entities
{
    public class User : BaseEntity
    {
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string FullName { get; set; } = null!;

        public string Country { get; set; } = null!;
        public string? Phone { get; set; }

        public Language Language { get; set; }

        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }

}
