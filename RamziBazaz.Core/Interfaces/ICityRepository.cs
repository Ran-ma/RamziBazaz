using RamziBazaz.Core.Entities;

namespace RamziBazaz.Core.Interfaces;

public interface ICityRepository : IRepository<City>
{
    Task<City?> GetBySlugAsync(string slug);
    Task<IReadOnlyList<City>> GetActiveAsync();
}
