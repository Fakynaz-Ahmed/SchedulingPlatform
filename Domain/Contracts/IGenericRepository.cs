using System.Linq.Expressions;

namespace Domain.Contracts
{
    public interface IGenericRepository<T> where T : class
    {
        Task AddAsync(T entity);
        Task DeleteAsync(T entity);
        Task<IEnumerable<T>> GetAllAsync(int pageNumber, int pageSize);
        Task<T?> GetByIdAsync(int id);
        Task<T> UpdateAsync(T entity);
        Task<IEnumerable<T>> GetAllAsync();
        Task<bool> IsExist(Expression<Func<T, bool>> predicate);
        Task<T?> GetByCriteriaAsync(Expression<Func<T, bool>> predicate);
    }
}