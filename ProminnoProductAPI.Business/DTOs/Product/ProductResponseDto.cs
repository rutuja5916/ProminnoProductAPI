using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProminnoProductAPI.Business.DTOs.Product
{
    public class ProductResponseDto
    {
        public int Id { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string ProductDescription { get; set; } = string.Empty;

        public List<ProductBrandResponseDto> Brands { get; set; } = new();

        public decimal TotalPrice { get; set; }
    }
}
