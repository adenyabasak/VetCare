using System.Linq.Expressions;
using VetCare.Entities.Abstract;

namespace VetCare.Business.Abstract
{
    public interface IGenericService<T>
        where T : BaseEntity
    {
        Task<List<T>> GetAllAsync(
            Expression<Func<T, bool>>? filter = null,
            params Expression<Func<T, object>>[] includes);

        Task<T?> GetByIdAsync(int id);

        Task AddAsync(T entity);

        Task UpdateAsync(T entity);

        Task DeleteAsync(T entity);

        Task<int> CountAsync(
            Expression<Func<T, bool>>? filter = null);
    }
}