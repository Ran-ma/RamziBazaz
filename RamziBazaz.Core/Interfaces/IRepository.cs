using RamziBazaz.Core.Common;

namespace RamziBazaz.Core.Interfaces
{
    public interface IRepository<T> where T : BaseEntity
    {
        Task<IReadOnlyList<T>> GetAllAsync();
        Task<T?> GetByIdAsync(Guid id);

        Task<T> AddAsync(T entity);
        Task UpdateAsync(T entity);

        /// <summary>
        /// Soft delete (IsDeleted = true). Returns true if deleted, false if not found.
        /// </summary>
        Task<bool> SoftDeleteAsync(Guid id);
    }
}
