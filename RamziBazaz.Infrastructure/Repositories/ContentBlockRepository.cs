using Microsoft.EntityFrameworkCore;
using RamziBazaz.Core.Entities;
using RamziBazaz.Core.Interfaces;
using RamziBazaz.Infrastructure.Data;

namespace RamziBazaz.Infrastructure.Repositories;

public class ContentBlockRepository : IContentBlockRepository
{
    private readonly AppDbContext _db;
    public ContentBlockRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<ContentBlock>> GetByPageAsync(Guid pageId, bool onlyEnabled)
    {
        var q = _db.ContentBlocks
            .AsNoTracking()
            .Where(x => x.PageId == pageId && !x.IsDeleted);

        if (onlyEnabled)
            q = q.Where(x => x.IsEnabled);

        return await q
            .OrderBy(x => x.SortOrder)
            .ToListAsync();
    }

    public Task<ContentBlock?> GetByIdAsync(Guid id)
        => _db.ContentBlocks
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

    public async Task<ContentBlock> AddAsync(ContentBlock block)
    {
        _db.ContentBlocks.Add(block);
        await _db.SaveChangesAsync();
        return block;
    }

    public async Task UpdateAsync(ContentBlock block)
    {
        _db.ContentBlocks.Update(block);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> SoftDeleteAsync(Guid id)
    {
        var block = await _db.ContentBlocks
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (block == null) return false;

        block.IsDeleted = true;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task ResequenceAsync(Guid pageId)
    {
        var items = await _db.ContentBlocks
            .Where(x => x.PageId == pageId && !x.IsDeleted)
            .OrderBy(x => x.SortOrder)
            .ToListAsync();

        for (int i = 0; i < items.Count; i++)
            items[i].SortOrder = i * 10; // gaps for easy inserts

        await _db.SaveChangesAsync();
    }
}
