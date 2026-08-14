using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProminnoProductAPI.Business.DTOs.Seller;
using ProminnoProductAPI.Business.Interfaces;

namespace ProminnoProductAPI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class SellerController : ControllerBase
    {
        private readonly ISellerService _sellerService;

        public SellerController(ISellerService sellerService)
        {
            _sellerService = sellerService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateSeller(
            [FromBody] CreateSellerRequestDto request)
        {
            var response = await _sellerService
                .CreateSellerAsync(request);

            return StatusCode(
                StatusCodes.Status201Created,
                response);
        }

        [HttpGet]
        public async Task<IActionResult> GetSellers(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var response = await _sellerService
                .GetSellersAsync(pageNumber, pageSize);

            return Ok(response);
        }
    }
}