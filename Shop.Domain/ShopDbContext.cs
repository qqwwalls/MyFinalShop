using Microsoft.EntityFrameworkCore;
using Shop.Domain.Entities;
using System.Reflection;

namespace Shop.Domain;

public class ShopDbContext : DbContext
{

    public ShopDbContext(DbContextOptions<ShopDbContext> options) : base(options)
    {
    }


    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();

 protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Product>()
        .HasMany(p => p.Categories)
        .WithMany(c => c.Products)
        .UsingEntity(j => j.ToTable("ProductCategories")); 
}
}