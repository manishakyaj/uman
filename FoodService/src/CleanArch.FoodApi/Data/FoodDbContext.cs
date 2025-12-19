using CleanArch.FoodApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CleanArch.FoodApi.Data
{
    public class FoodDbContext : DbContext
    {
        public FoodDbContext(DbContextOptions<FoodDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>().ToTable("product", schema: "public");
            modelBuilder.Entity<Category>().ToTable("category", schema: "public");
        }
    }
}