using ProminnoProductAPI.Data.Context;
using ProminnoProductAPI.Data.Entities;
using ProminnoProductAPI.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProminnoProductAPI.Data.Repositories.Implementations
{
    public class AuthRepository : IAuthRepository
    {
        private readonly ApplicationDbContext _context;

        public AuthRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Admin?> GetAdminByEmailAsync(string email)
        {
            return await _context.Admins
                .FirstOrDefaultAsync(x => x.Email == email);
        }

        public async Task<Seller?> GetSellerByEmailAsync(string email)
        {
            return await _context.Sellers
                .FirstOrDefaultAsync(x => x.Email == email);
        }
    }
}

