using RamziBazaz.Core.Entities;

namespace RamziBazaz.Core.Interfaces
{
    public interface IHotelRepository : IRepository<Hotel>
    {
        Task<IReadOnlyList<Hotel>> GetByCityIdAsync(Guid cityId);
    }
}
