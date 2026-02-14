using RamziBazaz.Core.Entities;

namespace RamziBazaz.Core.Interfaces;

public interface IBlogPostRepository
{
    Task<IReadOnlyList<BlogPost>> GetLatestAsync(int take, bool onlyPublished);
    Task<IReadOnlyList<BlogPost>> SearchAsync(string? category, string? q, int page, int pageSize, bool onlyPublished);

    Task<BlogPost?> GetByIdAsync(Guid id);
    Task<BlogPost?> GetBySlugAsync(string slug);

    Task<BlogPost> AddAsync(BlogPost post);
    Task UpdateAsync(BlogPost post);

    /// <summary>
    /// Soft delete (IsDeleted = true). Returns true if deleted, false if not found.
    /// </summary>
    Task<bool> SoftDeleteAsync(Guid id);
}
