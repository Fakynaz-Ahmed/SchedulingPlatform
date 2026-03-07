using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contracts
{
    public interface IAvailabilityRepository : IGenericRepository<AvailabilitySlot>
    {
        Task<AvailabilitySlot?> GetAvailableSlotAsync(int ProviderId, DateTime StartTime, DateTime endTime);
    }
}
