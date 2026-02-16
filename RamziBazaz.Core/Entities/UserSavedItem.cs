using RamziBazaz.Core.Common;
using System.ComponentModel.DataAnnotations;

namespace RamziBazaz.Core.Entities;

public class UserSavedItem : BaseEntity
{
    [Required, StringLength(450)]
    public string UserId { get; set; } = "";   // AspNetUsers.Id (string)

    [Required, StringLength(20)]
    public string ItemType { get; set; } = ""; // "Hotel" | "Market" | "Blog"

    public Guid ItemId { get; set; }           // HotelId/MarketId/BlogId

    public DateTime SavedAtUtc { get; set; } = DateTime.UtcNow;
}
