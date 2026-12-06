using System.Linq.Expressions;
using VetCare.Entities.Abstract;

namespace VetCare.DataAccess.Abstract
{
    public interface IGenericRepository<T>
        where T : BaseEntity
    {
        Task<List<T>> GetAllAsync(
            Expression<Func<T, bool>>? filter = null,
            params Expression<Func<T, object>>[] includes);

        Task<T?> GetByIdAsync(int id);

        Task<T?> GetAsync(
            Expression<Func<T, bool>> filter,
            params Expression<Func<T, object>>[] includes);

        Task AddAsync(T entity);

        void Update(T entity);

        void Delete(T entity);

        Task<int> SaveChangesAsync();

        Task<int> CountAsync(
            Expression<Func<T, bool>>? filter = null);
    }
}