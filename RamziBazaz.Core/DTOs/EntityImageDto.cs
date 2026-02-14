using RamziBazaz.Core.Enums;

namespace RamziBazaz.Core.DTOs;

public class EntityImageDto
{
    public Guid Id { get; set; }
    public Guid EntityId { get; set; }
    public ReviewEntityType EntityType { get; set; }

    public string ImageUrl { get; set; } = "";
    public bool IsCover { get; set; }
    public int SortOrder { get; set; }
}
