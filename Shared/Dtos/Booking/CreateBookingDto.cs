using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.Booking
{
    public class CreateBookingDto
    {
        public int ServiceId { get; set; }
        public DateTime StartTime { get; set; }

    }
}
