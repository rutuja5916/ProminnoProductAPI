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
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Product product)
        {
            await _context.Products.AddAsync(product);
        }

        public async Task<Product?> GetByIdAsync(int productId)
        {
            return await _context.Products
                .Include(x => x.ProductBrands)
                .ThenInclude(x => x.Brand)
                .FirstOrDefaultAsync(x => x.Id == productId);
        }

        public async Task<(List<Product> Products, int TotalCount)> GetPagedBySellerAsync(
            int sellerId,
            int pageNumber,
            int pageSize)
        {
            var query = _context.Products
                .Where(x => x.SellerId == sellerId)
                .Include(x => x.ProductBrands)
                .ThenInclude(x => x.Brand)
                .AsNoTracking();

            var totalCount = await query.CountAsync();

            var products = await query
                .OrderByDescending(x => x.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (products, totalCount);
        }

        public async Task<bool> ExistsAsync(int productId)
        {
            return await _context.Products
                .AnyAsync(x => x.Id == productId);
        }

        public async Task DeleteAsync(Product product)
        {
            _context.Products.Remove(product);

            await Task.CompletedTask;
        }

        public async Task<Brand?> GetBrandByNameAsync(string name)
        {
            return await _context.Brands
                .FirstOrDefaultAsync(x => x.Name == name);
        }

        public async Task AddBrandAsync(Brand brand)
        {
            await _context.Brands.AddAsync(brand);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
