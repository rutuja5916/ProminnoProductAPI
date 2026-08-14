using ProminnoProductAPI.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProminnoProductAPI.Data.Repositories.Interfaces
{
    public interface IAuthRepository
    {
        Task<Admin?> GetAdminByEmailAsync(string email);

        Task<Seller?> GetSellerByEmailAsync(string email);
    }
}
