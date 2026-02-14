using RamziBazaz.Core.Entities;

namespace RamziBazaz.Core.Interfaces;

public interface IContentBlockRepository
{
    Task<IReadOnlyList<ContentBlock>> GetByPageAsync(Guid pageId, bool onlyEnabled);
    Task<ContentBlock?> GetByIdAsync(Guid id);

    Task<ContentBlock> AddAsync(ContentBlock block);
    Task UpdateAsync(ContentBlock block);

    /// <summary>
    /// Soft delete (IsDeleted = true). Returns true if deleted, false if not found.
    /// </summary>
    Task<bool> SoftDeleteAsync(Guid id);

    Task ResequenceAsync(Guid pageId); // ensure sort orders are clean
}
