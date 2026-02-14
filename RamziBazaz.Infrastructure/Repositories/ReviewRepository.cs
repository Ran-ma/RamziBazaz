using Microsoft.EntityFrameworkCore;
using RamziBazaz.Core.Entities;
using RamziBazaz.Core.Enums;
using RamziBazaz.Core.Interfaces;
using RamziBazaz.Infrastructure.Data;

namespace RamziBazaz.Infrastructure.Repositories;

public class ReviewRepository : Repository<Review>, IReviewRepository
{
    public ReviewRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Review>> GetAllForAdminAsync()
    {
        return await _context.Reviews
            .AsNoTracking()
            .Where(r => !r.IsDeleted)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Review>> GetVisibleByEntityAsync(ReviewEntityType type, Guid entityId)
    {
        return await _context.Reviews
            .AsNoTracking()
            .Where(r =>
                !r.IsDeleted &&
                !r.IsHidden &&
                r.EntityType == type &&
                r.EntityId == entityId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }
}
