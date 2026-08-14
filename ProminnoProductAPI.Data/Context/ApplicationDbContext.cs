using Microsoft.EntityFrameworkCore;
using ProminnoProductAPI.Data.Entities;

namespace ProminnoProductAPI.Data.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Admin> Admins { get; set; }

        public DbSet<Seller> Sellers { get; set; }

        public DbSet<Skill> Skills { get; set; }

        public DbSet<SellerSkill> SellerSkills { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<Brand> Brands { get; set; }

        public DbSet<ProductBrand> ProductBrands { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // SellerSkill composite key
            modelBuilder.Entity<SellerSkill>()
                .HasKey(x => new { x.SellerId, x.SkillId });

            modelBuilder.Entity<SellerSkill>()
                .HasOne(x => x.Seller)
                .WithMany(x => x.SellerSkills)
                .HasForeignKey(x => x.SellerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SellerSkill>()
                .HasOne(x => x.Skill)
                .WithMany(x => x.SellerSkills)
                .HasForeignKey(x => x.SkillId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seller -> Product
            modelBuilder.Entity<Product>()
                .HasOne(x => x.Seller)
                .WithMany(x => x.Products)
                .HasForeignKey(x => x.SellerId)
                .OnDelete(DeleteBehavior.Cascade);

            // ProductBrand composite key
            modelBuilder.Entity<ProductBrand>()
                .HasKey(x => new { x.ProductId, x.BrandId });

            // Product -> ProductBrand
            modelBuilder.Entity<ProductBrand>()
                .HasOne(x => x.Product)
                .WithMany(x => x.ProductBrands)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Brand -> ProductBrand
            modelBuilder.Entity<ProductBrand>()
                .HasOne(x => x.Brand)
                .WithMany(x => x.ProductBrands)
                .HasForeignKey(x => x.BrandId)
                .OnDelete(DeleteBehavior.Cascade);

            // Decimal precision
            modelBuilder.Entity<ProductBrand>()
                .Property(x => x.Price)
                .HasPrecision(18, 2);

            // Unique Admin Email
            modelBuilder.Entity<Admin>()
                .HasIndex(x => x.Email)
                .IsUnique();

            // Unique Seller Email
            modelBuilder.Entity<Seller>()
                .HasIndex(x => x.Email)
                .IsUnique();

            // Unique Skill Name
            modelBuilder.Entity<Skill>()
                .HasIndex(x => x.Name)
                .IsUnique();

            // Unique Brand Name
            modelBuilder.Entity<Brand>()
                .HasIndex(x => x.Name)
                .IsUnique();
        }
    }
}