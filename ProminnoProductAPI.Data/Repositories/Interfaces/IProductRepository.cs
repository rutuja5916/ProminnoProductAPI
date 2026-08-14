using ProminnoProductAPI.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProminnoProductAPI.Data.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task AddAsync(Product product);

        Task<Product?> GetByIdAsync(int productId);

        Task<(List<Product> Products, int TotalCount)> GetPagedBySellerAsync(
            int sellerId,
            int pageNumber,
            int pageSize);

        Task<bool> ExistsAsync(int productId);

        Task DeleteAsync(Product product);

        Task<Brand?> GetBrandByNameAsync(string name);

        Task AddBrandAsync(Brand brand);

        Task SaveChangesAsync();
    }
}
