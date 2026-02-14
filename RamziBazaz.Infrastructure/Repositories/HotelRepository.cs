using Microsoft.EntityFrameworkCore;
using RamziBazaz.Core.Entities;
using RamziBazaz.Core.Interfaces;
using RamziBazaz.Infrastructure.Data;

namespace RamziBazaz.Infrastructure.Repositories;

public class HotelRepository : Repository<Hotel>, IHotelRepository
{
    public HotelRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Hotel>> GetByCityIdAsync(Guid cityId)
    {
        return await _context.Hotels
            .AsNoTracking()
            .Where(x => x.CityId == cityId && !x.IsDeleted)
            .OrderBy(x => x.Name)
            .ToListAsync();
    }
}
