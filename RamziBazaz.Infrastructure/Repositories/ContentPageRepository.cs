using Microsoft.EntityFrameworkCore;
using RamziBazaz.Core.Entities;
using RamziBazaz.Core.Interfaces;
using RamziBazaz.Infrastructure.Data;

namespace RamziBazaz.Infrastructure.Repositories;

public class ContentPageRepository : IContentPageRepository
{
    private readonly AppDbContext _db;
    public ContentPageRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<ContentPage>> GetByCityAsync(Guid cityId, bool onlyPublished)
    {
        var q = _db.ContentPages
            .AsNoTracking()
            .Where(x => x.CityId == cityId && !x.IsDeleted);

        if (onlyPublished)
            q = q.Where(x => x.IsPublished);

        return await q
            .OrderBy(x => x.Section)
            .ThenBy(x => x.SortOrder)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<ContentPage>> GetByCitySectionAsync(Guid cityId, string section, bool onlyPublished)
    {
        section = section?.Trim() ?? "";

        var q = _db.ContentPages
            .AsNoTracking()
            .Where(x => x.CityId == cityId && x.Section == section && !x.IsDeleted);

        if (onlyPublished)
            q = q.Where(x => x.IsPublished);

        return await q
            .OrderBy(x => x.SortOrder)
            .ToListAsync();
    }

    public Task<ContentPage?> GetByIdAsync(Guid id)
        => _db.ContentPages
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

    public Task<ContentPage?> GetByCitySlugAsync(Guid cityId, string slug, bool onlyPublished)
    {
        slug = slug?.Trim().ToLowerInvariant() ?? "";

        var q = _db.ContentPages
            .AsNoTracking()
            .Where(x => x.CityId == cityId && x.Slug == slug && !x.IsDeleted);

        if (onlyPublished)
            q = q.Where(x => x.IsPublished);

        return q.FirstOrDefaultAsync();
    }

    public async Task<ContentPage> AddAsync(ContentPage page)
    {
        // Optional normalize slug
        if (!string.IsNullOrWhiteSpace(page.Slug))
            page.Slug = page.Slug.Trim().ToLowerInvariant();

        _db.ContentPages.Add(page);
        await _db.SaveChangesAsync();
        return page;
    }

    public async Task UpdateAsync(ContentPage page)
    {
        if (!string.IsNullOrWhiteSpace(page.Slug))
            page.Slug = page.Slug.Trim().ToLowerInvariant();

        _db.ContentPages.Update(page);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> SoftDeleteAsync(Guid id)
    {
        var page = await _db.ContentPages
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (page == null) return false;

        page.IsDeleted = true;
        await _db.SaveChangesAsync();
        return true;
    }
}
