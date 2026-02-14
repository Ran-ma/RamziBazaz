using RamziBazaz.Core.Common;
using RamziBazaz.Core.Enums;

namespace RamziBazaz.Core.Entities;

public class EntityImage : BaseEntity
{
    public Guid EntityId { get; set; }
    public ReviewEntityType EntityType { get; set; } // reuse enum: Hotel / Market

    public string ImageUrl { get; set; } = "";

    public bool IsCover { get; set; } = false;
    public int SortOrder { get; set; } = 0;
}
