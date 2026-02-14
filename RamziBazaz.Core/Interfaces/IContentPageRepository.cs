using RamziBazaz.Core.Entities;

namespace RamziBazaz.Core.Interfaces;

public interface IContentPageRepository
{
    Task<IReadOnlyList<ContentPage>> GetByCityAsync(Guid cityId, bool onlyPublished);
    Task<IReadOnlyList<ContentPage>> GetByCitySectionAsync(Guid cityId, string section, bool onlyPublished);

    Task<ContentPage?> GetByIdAsync(Guid id);
    Task<ContentPage?> GetByCitySlugAsync(Guid cityId, string slug, bool onlyPublished);

    Task<ContentPage> AddAsync(ContentPage page);
    Task UpdateAsync(ContentPage page);

    /// <summary>
    /// Soft delete (IsDeleted = true). Returns true if deleted, false if not found.
    /// </summary>
    Task<bool> SoftDeleteAsync(Guid id);
}
