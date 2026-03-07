using Domain.Contracts;
using Microsoft.EntityFrameworkCore.Storage;
using ServiceAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _dbContext;
        private IDbContextTransaction _transaction;
        public IUserRepository _userRepository { get; }
        public IServiceRepository _serviceRepository { get; }
        public IAvailabilityRepository _availabilityRepository { get; }
        public IBookingRepository _bookingRepository { get; }
        public UnitOfWork(ApplicationDbContext dbContext , IUserRepository user , IServiceRepository serviceRepository , IAvailabilityRepository availabilityRepository , IBookingRepository bookingRepository)
        {
            _dbContext = dbContext;
            _userRepository = user;
            _serviceRepository = serviceRepository;
            _availabilityRepository = availabilityRepository;
            _bookingRepository = bookingRepository;
        }
        public async Task<int> SaveChangesAsync() => await _dbContext.SaveChangesAsync();
        public async Task BeginTransactionAsync() => _transaction = await _dbContext.Database.BeginTransactionAsync();
        public async Task CommitTransactionAsync()
        {
            try
            {
                await _dbContext.SaveChangesAsync();
                await _transaction.CommitAsync();
            }
            catch
            {
                await RollbackTransactionAsync();
                throw;
            }
        }
        public async Task RollbackTransactionAsync() => await _transaction.RollbackAsync();

    }
}
