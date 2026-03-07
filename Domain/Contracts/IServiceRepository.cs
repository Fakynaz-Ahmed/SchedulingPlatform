using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contracts
{
    public interface IServiceRepository : IGenericRepository<Entities.Service>
    {
        Task<IEnumerable<Entities.Service>> GetAllAsync(int pageNumber, int pageSize , string search);
        Task<List<Domain.Entities.Service>> GetAllByProviderIdAsync(int userId);
    }
}
