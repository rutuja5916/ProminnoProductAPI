using ProminnoProductAPI.Business.DTOs.Product;
using ProminnoProductAPI.Business.Interfaces;
using ProminnoProductAPI.Data.Entities;
using ProminnoProductAPI.Data.Repositories.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace ProminnoProductAPI.Business.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ProductResponseDto> CreateProductAsync(
            int sellerId,
            CreateProductRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.ProductName))
            {
                throw new ArgumentException(
                    "Product name is required.");
            }

            if (string.IsNullOrWhiteSpace(request.ProductDescription))
            {
                throw new ArgumentException(
                    "Product description is required.");
            }

            if (request.Brands == null || request.Brands.Count == 0)
            {
                throw new ArgumentException(
                    "At least one brand is required.");
            }

            var product = new Product
            {
                SellerId = sellerId,
                Name = request.ProductName.Trim(),
                Description = request.ProductDescription.Trim()
            };

            foreach (var brandRequest in request.Brands)
            {
                if (string.IsNullOrWhiteSpace(brandRequest.BrandName))
                {
                    throw new ArgumentException(
                        "Brand name is required.");
                }

                if (brandRequest.Price <= 0)
                {
                    throw new ArgumentException(
                        "Brand price must be greater than zero.");
                }

                var brand = await _productRepository
                    .GetBrandByNameAsync(
                        brandRequest.BrandName.Trim());

                if (brand == null)
                {
                    brand = new Brand
                    {
                        Name = brandRequest.BrandName.Trim()
                    };

                    await _productRepository.AddBrandAsync(brand);

                    await _productRepository.SaveChangesAsync();
                }

                product.ProductBrands.Add(new ProductBrand
                {
                    Product = product,
                    Brand = brand,
                    Detail = brandRequest.Detail.Trim(),
                    Image = brandRequest.Image?.Trim() ?? string.Empty,
                    Price = brandRequest.Price
                });
            }

            await _productRepository.AddAsync(product);

            await _productRepository.SaveChangesAsync();

            return MapToResponse(product);
        }

        public async Task<PagedProductResponseDto> GetProductsAsync(
            int sellerId,
            int pageNumber,
            int pageSize)
        {
            if (pageNumber <= 0)
            {
                throw new ArgumentException(
                    "Page number must be greater than zero.");
            }

            if (pageSize <= 0)
            {
                throw new ArgumentException(
                    "Page size must be greater than zero.");
            }

            if (pageSize > 100)
            {
                pageSize = 100;
            }

            var result = await _productRepository
                .GetPagedBySellerAsync(
                    sellerId,
                    pageNumber,
                    pageSize);

            var products = result.Products
                .Select(MapToResponse)
                .ToList();

            return new PagedProductResponseDto
            {
                Products = products,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = result.TotalCount,
                TotalPages = (int)Math.Ceiling(
                    result.TotalCount / (double)pageSize)
            };
        }

        public async Task DeleteProductAsync(
            int sellerId,
            int productId)
        {
            var product = await _productRepository
                .GetByIdAsync(productId);

            if (product == null)
            {
                throw new KeyNotFoundException(
                    "Product not found.");
            }

            if (product.SellerId != sellerId)
            {
                throw new UnauthorizedAccessException(
                    "You are not authorized to delete this product.");
            }

            await _productRepository.DeleteAsync(product);

            await _productRepository.SaveChangesAsync();
        }

        public async Task<byte[]> GenerateProductPdfAsync(
            int sellerId,
            int productId)
        {
            var product = await _productRepository
                .GetByIdAsync(productId);

            if (product == null)
            {
                throw new KeyNotFoundException(
                    "Product not found.");
            }

            if (product.SellerId != sellerId)
            {
                throw new UnauthorizedAccessException(
                    "You are not authorized to view this product.");
            }

            return GeneratePdf(product);
        }

        private static ProductResponseDto MapToResponse(
            Product product)
        {
            var brands = product.ProductBrands
                .Select(x => new ProductBrandResponseDto
                {
                    BrandName = x.Brand.Name,
                    Detail = x.Detail,
                    Image = x.Image,
                    Price = x.Price
                })
                .ToList();

            return new ProductResponseDto
            {
                Id = product.Id,
                ProductName = product.Name,
                ProductDescription = product.Description,
                Brands = brands,
                TotalPrice = brands.Sum(x => x.Price)
            };
        }

        private static byte[] GeneratePdf(Product product)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);

                    page.Header()
                        .Text("Product Details")
                        .FontSize(24)
                        .Bold();

                    page.Content()
                        .PaddingVertical(20)
                        .Column(column =>
                        {
                            column.Spacing(10);

                            column.Item()
                                .Text($"Product: {product.Name}")
                                .FontSize(18)
                                .Bold();

                            column.Item()
                                .Text($"Description: {product.Description}")
                                .FontSize(12);

                            column.Item()
                                .PaddingTop(15)
                                .Text("Brand Details")
                                .FontSize(16)
                                .Bold();

                            foreach (var productBrand in product.ProductBrands)
                            {
                                column.Item()
                                    .Border(1)
                                    .Padding(10)
                                    .Column(brandColumn =>
                                    {
                                        brandColumn.Spacing(5);

                                        brandColumn.Item()
                                            .Text($"Brand: {productBrand.Brand.Name}")
                                            .Bold();

                                        brandColumn.Item()
                                            .Text($"Detail: {productBrand.Detail}");

                                        brandColumn.Item()
                                            .Text($"Image: {productBrand.Image}");

                                        brandColumn.Item()
                                            .Text(
                                                $"Price: ₹{productBrand.Price:N2}");
                                    });
                            }

                            var totalPrice = product.ProductBrands
                                .Sum(x => x.Price);

                            column.Item()
                                .PaddingTop(15)
                                .AlignRight()
                                .Text($"Total Price: ₹{totalPrice:N2}")
                                .FontSize(16)
                                .Bold();
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(text =>
                        {
                            text.Span("Prominno Product API");
                        });
                });
            });

            return document.GeneratePdf();
        }
    }
}