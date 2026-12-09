
using Application.UserApp.IRepos;
using Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories.UserRepos
{
    public class UserValidationRepository : IUserValidationRepository
    {
        private readonly NetEquusDbContext _context;

        public UserValidationRepository(NetEquusDbContext context)
        {
            _context = context;
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return  _context.Users.Any(u => u.Email == email);
        }
    }
}
