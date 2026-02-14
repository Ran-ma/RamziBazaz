using RamziBazaz.Core.Entities;
using RamziBazaz.Core.Enums;

namespace RamziBazaz.Core.Interfaces;

public interface IReviewRepository : IRepository<Review>
{
    Task<IReadOnlyList<Review>> GetAllForAdminAsync();
    Task<IReadOnlyList<Review>> GetVisibleByEntityAsync(ReviewEntityType type, Guid entityId);
}
