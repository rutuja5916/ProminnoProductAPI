using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProminnoProductAPI.Data.Entities
{
    public class SellerSkill
    {
        public int SellerId { get; set; }

        public Seller Seller { get; set; } = null!;

        public int SkillId { get; set; }

        public Skill Skill { get; set; } = null!;
    }
}
