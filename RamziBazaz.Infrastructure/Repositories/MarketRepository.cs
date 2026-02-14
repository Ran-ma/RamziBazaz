using Microsoft.EntityFrameworkCore;
using RamziBazaz.Core.Entities;
using RamziBazaz.Core.Interfaces;
using RamziBazaz.Infrastructure.Data;

namespace RamziBazaz.Infrastructure.Repositories;

public class MarketRepository : Repository<Market>, IMarketRepository
{
    public MarketRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Market>> GetByCityIdAsync(Guid cityId)
    {
        return await _context.Markets
            .AsNoTracking()
            .Where(x => x.CityId == cityId && !x.IsDeleted)
            .OrderBy(x => x.Name)
            .ToListAsync();
    }
}
