using Domain.Contracts;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Shared.Dtos.Booking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Data.Repositories
{
    public class BookingRepository(ApplicationDbContext _dbContext) : GenericRepository<Booking>(_dbContext) , IBookingRepository
    {
        public async Task<bool> GetOverlappingBookingAsync(int serviceId, DateTime startTime,DateTime endTime)
        {
            var BookingIsExist = _dbContext.Bookings.Any(b =>
                b.ServiceId == serviceId && startTime < b.EndTime&& endTime > b.StartTime &&
                b.Status != BookingStatus.Cancelled);
            if (BookingIsExist) 
                return true;
            return false;

        }

        public IEnumerable<Booking> GetAllByCustomerIdAsync(int customerId)
        {
            return  _dbContext.Bookings.Where(b => b.CustomerId == customerId && b.Status != BookingStatus.Cancelled)
                                       .Include(b => b.Service);
        }
        

    }
}
