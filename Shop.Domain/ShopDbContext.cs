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
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        
    }
}