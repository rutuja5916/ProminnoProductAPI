using ProminnoProductAPI.Business.DTOs.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProminnoProductAPI.Business.Interfaces
{
    public interface IProductService
    {
        Task<ProductResponseDto> CreateProductAsync(
            int sellerId,
            CreateProductRequestDto request);

        Task<PagedProductResponseDto> GetProductsAsync(
            int sellerId,
            int pageNumber,
            int pageSize);

        Task<byte[]> GenerateProductPdfAsync(
            int sellerId,
            int productId);

        Task DeleteProductAsync(
            int sellerId,
            int productId);
    }
}
