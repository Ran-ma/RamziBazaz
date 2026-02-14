using RamziBazaz.Core.Entities;

namespace RamziBazaz.Core.Interfaces
{
    public interface IMarketRepository : IRepository<Market>
    {
        Task<IReadOnlyList<Market>> GetByCityIdAsync(Guid cityId);
    }

}
