using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProminnoProductAPI.Data.Entities
{
    public class Product
    {
        public int Id { get; set; }

        public int SellerId { get; set; }

        public Seller Seller { get; set; } = null!;

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public ICollection<ProductBrand> ProductBrands { get; set; }
            = new List<ProductBrand>();
    }
}
