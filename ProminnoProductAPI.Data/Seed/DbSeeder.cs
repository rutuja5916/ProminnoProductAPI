using ProminnoProductAPI.Data.Context;
using ProminnoProductAPI.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProminnoProductAPI.Data.Seed
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // Seed Admin
            if (!context.Admins.Any())
            {
                var admin = new Admin
                {
                    Email = "admin@prominno.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123")
                };

                await context.Admins.AddAsync(admin);
            }

            // Seed Skills
            if (!context.Skills.Any())
            {
                var skills = new List<Skill>
                {
                    new Skill { Name = ".NET" },
                    new Skill { Name = "React" },
                    new Skill { Name = "SQL" },
                    new Skill { Name = "Azure" },
                    new Skill { Name = "Angular" }
                };

                await context.Skills.AddRangeAsync(skills);
            }

            await context.SaveChangesAsync();
        }
    }
}

