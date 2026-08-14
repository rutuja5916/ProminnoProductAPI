using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProminnoProductAPI.Business.DTOs.Product;
using ProminnoProductAPI.Business.Interfaces;

namespace ProminnoProductAPI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Seller")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(
            [FromBody] CreateProductRequestDto request)
        {
            var sellerId = GetSellerId();

            var response = await _productService
                .CreateProductAsync(sellerId, request);

            return StatusCode(
                StatusCodes.Status201Created,
                response);
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var sellerId = GetSellerId();

            var response = await _productService
                .GetProductsAsync(
                    sellerId,
                    pageNumber,
                    pageSize);

            return Ok(response);
        }

        [HttpDelete("{productId:int}")]
        public async Task<IActionResult> DeleteProduct(
            int productId)
        {
            var sellerId = GetSellerId();

            await _productService
                .DeleteProductAsync(
                    sellerId,
                    productId);

            return NoContent();
        }

        [HttpGet("{productId:int}/pdf")]
        public async Task<IActionResult> GetProductPdf(
            int productId)
        {
            var sellerId = GetSellerId();

            var pdf = await _productService
                .GenerateProductPdfAsync(
                    sellerId,
                    productId);

            return File(
                pdf,
                "application/pdf",
                $"product-{productId}.pdf");
        }

        private int GetSellerId()
        {
            var sellerIdClaim = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(sellerIdClaim, out var sellerId))
            {
                throw new UnauthorizedAccessException(
                    "Invalid seller authentication.");
            }

            return sellerId;
        }
    }
}