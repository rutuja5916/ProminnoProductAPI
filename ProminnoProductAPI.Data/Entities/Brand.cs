using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProminnoProductAPI.Data.Entities
{
    public class Brand
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public ICollection<ProductBrand> ProductBrands { get; set; }
            = new List<ProductBrand>();
    }
}
