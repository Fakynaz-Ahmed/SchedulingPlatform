using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Data.Repositories
{
    public class UserRepository(ApplicationDbContext _dbContext) : GenericRepository<User>(_dbContext) , IUserRepository
    {
          
        public async Task<bool> IsEmailExist(string email)
        {
            return await _dbContext.Users.AnyAsync(u => u.Email == email);
        }
      
    }
}
