using Microsoft.EntityFrameworkCore;
using RamziBazaz.Core.Entities;
using RamziBazaz.Core.Interfaces;
using RamziBazaz.Infrastructure.Data;

namespace RamziBazaz.Infrastructure.Repositories;

public class CityRepository : Repository<City>, ICityRepository
{
    public CityRepository(AppDbContext context) : base(context) { }

    public async Task<City?> GetBySlugAsync(string slug)
    {
        slug = slug.Trim().ToLowerInvariant();

        return await _context.Cities
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Slug == slug && !x.IsDeleted);
    }

    // If you added GetActiveAsync() in the interface, keep this.
    // If you did NOT add it, remove this method.
    public async Task<IReadOnlyList<City>> GetActiveAsync()
    {
        return await _context.Cities
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.NameEn)
            .ToListAsync();
    }
}
