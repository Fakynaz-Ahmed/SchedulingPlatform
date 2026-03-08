
namespace Domain.Contracts
{
    public interface IUnitOfWork
    {
        IUserRepository _userRepository { get; }
        IServiceRepository _serviceRepository { get; }
        IAvailabilityRepository _availabilityRepository { get; }
        IBookingRepository _bookingRepository { get; }
        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}