

namespace Domain.Entities
{
    public class AvailabilitySlot
    {
        public int Id { get; set; }
        public int ProviderId { get; set; }
        public User Provider { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

    }
}
