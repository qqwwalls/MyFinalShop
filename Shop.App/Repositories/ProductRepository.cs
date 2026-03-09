using Microsoft.EntityFrameworkCore;
using Shop.Domain;
using Shop.Domain.Entities;
using System.Collections.Generic;
using System.Linq;

namespace Shop.App.Repositories;

public class ProductRepository
{
    private readonly ShopDbContext _context;

    public ProductRepository(ShopDbContext context)
    {
        _context = context;
    }

    public ShopDbContext GetContext()
    {
        return _context;
    }

    public ICollection<Product> GetProducts()
    {
        return _context.Products
            .Include(p => p.CategoryProducts)
                .ThenInclude(cp => cp.Category)
            .ToList();
    }

    public Product? GetProductByName(string name)
    {
        return _context.Products.FirstOrDefault(p => p.Name == name);
    }

    public List<Product> GetProductsNoTracking(int storeCount)
    {
        return _context.Products
            .AsNoTracking()
            .Where(p => p.Store == storeCount)
            .ToList();
    }
}