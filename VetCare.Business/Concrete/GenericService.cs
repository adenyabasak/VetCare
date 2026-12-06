using System.Linq.Expressions;
using VetCare.Business.Abstract;
using VetCare.DataAccess.Abstract;
using VetCare.Entities.Abstract;

namespace VetCare.Business.Concrete
{
    public class GenericService<T> : IGenericService<T>
        where T : BaseEntity
    {
        private readonly IGenericRepository<T> _repository;

        public GenericService(IGenericRepository<T> repository)
        {
            _repository = repository;
        }

        public async Task<List<T>> GetAllAsync(
            Expression<Func<T, bool>>? filter = null,
            params Expression<Func<T, object>>[] includes)
        {
            return await _repository.GetAllAsync(filter, includes);
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AddAsync(T entity)
        {
            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateAsync(T entity)
        {
            _repository.Update(entity);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(T entity)
        {
            _repository.Delete(entity);
            await _repository.SaveChangesAsync();
        }

        public async Task<int> CountAsync(
            Expression<Func<T, bool>>? filter = null)
        {
            return await _repository.CountAsync(filter);
        }
    }
}