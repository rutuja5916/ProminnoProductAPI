using ProminnoProductAPI.Business.DTOs.Seller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProminnoProductAPI.Business.Interfaces
{
    public interface ISellerService
    {
        Task<SellerResponseDto> CreateSellerAsync(
            CreateSellerRequestDto request);

        Task<SellerListResponseDto> GetSellersAsync(
            int pageNumber,
            int pageSize);
    }
}
