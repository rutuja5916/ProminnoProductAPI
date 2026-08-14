using Microsoft.EntityFrameworkCore;
using ProminnoProductAPI.Data.Context;
using ProminnoProductAPI.Data.Entities;
using ProminnoProductAPI.Data.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProminnoProductAPI.Data.Repositories.Implementations
{
    public class SellerRepository : ISellerRepository
    {
        private readonly ApplicationDbContext _context;

        public SellerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Seller?> GetByIdAsync(int id)
        {
            return await _context.Sellers
                .Include(x => x.SellerSkills)
                .ThenInclude(x => x.Skill)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Seller?> GetByEmailAsync(string email)
        {
            return await _context.Sellers
                .FirstOrDefaultAsync(x => x.Email == email);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Sellers
                .AnyAsync(x => x.Email == email);
        }

        public async Task AddAsync(Seller seller)
        {
            await _context.Sellers.AddAsync(seller);
        }

        public async Task<(List<Seller> Sellers, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize)
        {
            var query = _context.Sellers
                .Include(x => x.SellerSkills)
                .ThenInclude(x => x.Skill)
                .AsNoTracking();

            var totalCount = await query.CountAsync();

            var sellers = await query
                .OrderByDescending(x => x.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (sellers, totalCount);
        }

        public async Task<List<Skill>> GetSkillsByIdsAsync(List<int> skillIds)
        {
            return await _context.Skills
                .Where(x => skillIds.Contains(x.Id))
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
