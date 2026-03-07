using Domain.Contracts;
using Domain.Entities;
using Shared.Dtos.Booking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Data.Repositories
{
    public class AvailabilityRepository(ApplicationDbContext _dbContext) : GenericRepository<AvailabilitySlot>(_dbContext) , IAvailabilityRepository
    {
        public async Task<AvailabilitySlot?> GetAvailableSlotAsync(int ProviderId, DateTime StartTime, DateTime endTime)
        {
            var slot = _dbContext.AvailabilitySlots.FirstOrDefault(a =>
                a.ProviderId == ProviderId &&
                a.StartTime <= StartTime &&
                a.EndTime >= endTime);         
            return slot;
        }
    }
}
