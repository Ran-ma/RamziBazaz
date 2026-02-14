using Microsoft.EntityFrameworkCore;
using RamziBazaz.Core.Entities;
using RamziBazaz.Core.Interfaces;
using RamziBazaz.Infrastructure.Data;

namespace RamziBazaz.Infrastructure.Repositories;

public class BlogPostRepository : IBlogPostRepository
{
    private readonly AppDbContext _db;
    public BlogPostRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<BlogPost>> GetLatestAsync(int take, bool onlyPublished)
    {
        var q = _db.BlogPosts.AsNoTracking().Where(x => !x.IsDeleted);

        if (onlyPublished)
            q = q.Where(x => x.IsPublished);

        return await q
            .OrderByDescending(x => x.PublishedAt ?? x.CreatedAt)
            .ThenBy(x => x.SortOrder)
            .Take(take)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<BlogPost>> SearchAsync(string? category, string? qText, int page, int pageSize, bool onlyPublished)
    {
        var q = _db.BlogPosts.AsNoTracking().Where(x => !x.IsDeleted);

        if (onlyPublished)
            q = q.Where(x => x.IsPublished);

        if (!string.IsNullOrWhiteSpace(category))
            q = q.Where(x => x.Category == category);

        if (!string.IsNullOrWhiteSpace(qText))
        {
            qText = qText.Trim();

            q = q.Where(x =>
                x.TitleEn.Contains(qText) || x.TitleAr.Contains(qText) || x.TitleKu.Contains(qText) ||
                (x.ExcerptEn != null && x.ExcerptEn.Contains(qText)) ||
                (x.ExcerptAr != null && x.ExcerptAr.Contains(qText)) ||
                (x.ExcerptKu != null && x.ExcerptKu.Contains(qText)));
        }

        // Safety: normalize page/pageSize
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 12;

        return await q
            .OrderByDescending(x => x.PublishedAt ?? x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public Task<BlogPost?> GetByIdAsync(Guid id)
        => _db.BlogPosts.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

    public Task<BlogPost?> GetBySlugAsync(string slug)
        => _db.BlogPosts.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Slug == slug && !x.IsDeleted);

    public async Task<BlogPost> AddAsync(BlogPost post)
    {
        _db.BlogPosts.Add(post);
        await _db.SaveChangesAsync();
        return post;
    }

    public async Task UpdateAsync(BlogPost post)
    {
        _db.BlogPosts.Update(post);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> SoftDeleteAsync(Guid id)
    {
        var post = await _db.BlogPosts.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        if (post == null) return false;

        post.IsDeleted = true;
        await _db.SaveChangesAsync();
        return true;
    }
}
