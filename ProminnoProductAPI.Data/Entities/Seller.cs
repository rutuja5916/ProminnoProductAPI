using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProminnoProductAPI.Data.Entities
{
    public class Seller
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string MobileNo { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        public string State { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public ICollection<SellerSkill> SellerSkills { get; set; }
            = new List<SellerSkill>();

        public ICollection<Product> Products { get; set; }
            = new List<Product>();
    }
}
