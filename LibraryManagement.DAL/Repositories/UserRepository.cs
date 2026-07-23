using DAL.Interfaces;
using DAL.Interfaces.Generaic;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;


namespace DAL.Repositories
{
    public class UserRepository : GeneraicRepository<User>, IUserRepository
    {
        private readonly IAppDbContext _context;

        public UserRepository(IAppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<User?> GetByNameAsync(string username)
        {
            return await _context
                .GetDbSet<User>()
                .FirstOrDefaultAsync(x => x.Username == username);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context
                .GetDbSet<User>()
                .FirstOrDefaultAsync(x => x.Email == email);
        }
    }
}
