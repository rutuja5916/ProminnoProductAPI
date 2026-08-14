using ProminnoProductAPI.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProminnoProductAPI.Data.Repositories.Interfaces
{
    public interface ISellerRepository
    {
        Task<Seller?> GetByIdAsync(int id);

        Task<Seller?> GetByEmailAsync(string email);

        Task<bool> EmailExistsAsync(string email);

        Task AddAsync(Seller seller);

        Task<(List<Seller> Sellers, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize);

        Task<List<Skill>> GetSkillsByIdsAsync(List<int> skillIds);

        Task SaveChangesAsync();
    }
}
