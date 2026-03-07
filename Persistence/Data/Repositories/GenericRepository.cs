using Domain.Contracts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Data.Repositories
{
    public class GenericRepository<T>(ApplicationDbContext _dbContext) : IGenericRepository<T> where T : class
    {
        public  async Task AddAsync(T entity)
        {
            await _dbContext.AddAsync(entity);
        }
        public async Task DeleteAsync(T entity)
        {
            _dbContext.Remove(entity);
            await Task.CompletedTask;
        }
        public virtual async Task<IEnumerable<T>> GetAllAsync(int pageNumber, int pageSize)
        {
            var items = await _dbContext.Set<T>().Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return items;
        }
        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbContext.Set<T>().FindAsync(id).AsTask();
        }
        public Task<T> UpdateAsync(T entity)
        {
            _dbContext.Update(entity);
            return Task.FromResult(entity);
        }     
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            var items = await _dbContext.Set<T>().ToListAsync();
            return items;
        }   
        public async Task<bool> IsExist(Expression<Func<T, bool>> predicate)
        {
            return await _dbContext.Set<T>().AnyAsync(predicate);
        }
        public async Task<T?> GetByCriteriaAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbContext.Set<T>().FirstOrDefaultAsync(predicate);
        }
       

    }
}
