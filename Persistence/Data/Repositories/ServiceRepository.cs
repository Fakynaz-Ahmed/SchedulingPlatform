using Domain.Contracts;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Data.Repositories
{
    public class ServiceRepository(ApplicationDbContext _dbContext) : GenericRepository<Domain.Entities.Service>(_dbContext) , IServiceRepository
    {
        public async Task<IEnumerable<Domain.Entities.Service>> GetAllAsync(int pageNumber, int pageSize , string search)
        {
            if (!string.IsNullOrEmpty(search))
            {
                var items = await _dbContext.Services.Where(s => s.Name.Contains(search)).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
                return items;           
            }
            var allItems = await _dbContext.Services.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return allItems;

        }

        public async Task<List<Domain.Entities.Service>> GetAllByProviderIdAsync(int userId)
        {
            var services = await _dbContext.Services.Where(s => s.ProviderId == userId).Include(s => s.Bookings).ToListAsync();
            return services;
        }
    }
}
