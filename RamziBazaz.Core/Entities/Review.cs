using RamziBazaz.Core.Common;
using RamziBazaz.Core.Enums;

namespace RamziBazaz.Core.Entities
{
    public class Review : BaseEntity
    {
        public Guid UserId { get; set; }

        public ReviewEntityType EntityType { get; set; }
        public Guid EntityId { get; set; }

        public int Rating { get; set; } // 1–5
        public string? Comment { get; set; }
        public bool IsHidden { get; set; } = false; // ✅ NEW

        // Navigation
        public User User { get; set; } = null!;
    }

}
