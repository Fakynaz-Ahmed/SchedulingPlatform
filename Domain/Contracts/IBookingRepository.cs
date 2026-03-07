using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contracts
{
    public interface IBookingRepository : IGenericRepository<Booking>
    {
        Task<bool> GetOverlappingBookingAsync(int serviceId, DateTime startTime, DateTime endTime);
        IEnumerable<Booking> GetAllByCustomerIdAsync(int customerId);
    }
}
