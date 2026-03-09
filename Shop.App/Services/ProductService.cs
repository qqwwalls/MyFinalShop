using Shop.App.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Shop.App.Services;

public class ProductService
{
    private readonly ProductRepository _productRepository;

    public ProductService(ProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public void ShowAllProducts()
    {
        var products = _productRepository.GetProducts();
        Console.WriteLine("\n=== PRODUCT LIST ===");
        foreach (var p in products)
        {
            Console.Write($"{p.Name} | Price: {p.Price} | Store: {p.Store} | Categories: ");
            foreach (var cp in p.CategoryProducts)
            {
                Console.Write($"[{cp.Category.Name}] ");
            }
            Console.WriteLine();
        }
    }

    public void RunTrackingDemo()
    {
        Console.WriteLine("\n=== PART 1: TRACKING DEMO ===");
        
        var context = _productRepository.GetContext();
        var product = _productRepository.GetProductByName("Chocolate");

        if (product == null)
        {
            Console.WriteLine("Product 'Chocolate' not found in database.");
            return;
        }

        Console.WriteLine($"State before: {context.Entry(product).State}");

        product.Price += 5;

        var entry = context.Entry(product);
        Console.WriteLine($"State after change: {entry.State}");
        Console.WriteLine($"Original Price: {entry.OriginalValues["Price"]}");
        Console.WriteLine($"Current Price: {entry.CurrentValues["Price"]}");

        context.SaveChanges();
        Console.WriteLine($"State after SaveChanges: {entry.State}");
    }

    public void RunNoTrackingDemo()
    {
        Console.WriteLine("\n=== PART 2: NO TRACKING DEMO ===");

        var context = _productRepository.GetContext();
        var products = _productRepository.GetProductsNoTracking(0);

        if (products == null || !products.Any())
        {
            Console.WriteLine("No products with Store = 0 found.");
            return;
        }

        var product = products.First();
        Console.WriteLine($"Product: {product.Name}");
        Console.WriteLine($"State: {context.Entry(product).State}");

        product.Price += 5;
        Console.WriteLine($"State after change: {context.Entry(product).State}");

        context.SaveChanges();
        Console.WriteLine("SaveChanges called.");
    }
}