namespace RamziBazaz.Core.DTOs
{
    using RamziBazaz.Core.Enums;

    public class ReviewDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }

        public ReviewEntityType EntityType { get; set; }
        public Guid EntityId { get; set; }

        public int Rating { get; set; }   // 1..5
        public string? Comment { get; set; }
        public bool IsHidden { get; set; }
        public DateTime CreatedAt { get; set; }
    }

}
