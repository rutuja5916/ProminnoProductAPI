using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProminnoProductAPI.Business.DTOs.Product
{
    public class ProductBrandRequestDto
    {
        [Required]
        public string BrandName { get; set; } = string.Empty;

        [Required]
        public string Detail { get; set; } = string.Empty;

        public string Image { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }
    }
}
