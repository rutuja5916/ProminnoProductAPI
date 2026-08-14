using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProminnoProductAPI.Business.DTOs.Product
{
    public class ProductBrandResponseDto
    {
        public string BrandName { get; set; } = string.Empty;

        public string Detail { get; set; } = string.Empty;

        public string Image { get; set; } = string.Empty;

        public decimal Price { get; set; }
    }
}
