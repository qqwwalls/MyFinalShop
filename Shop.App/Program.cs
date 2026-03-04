using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shop.Domain;
using Shop.Domain.Entities;

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json")
    .Build();
var serviceProvider = new ServiceCollection()
    .AddDbContext<ShopDbContext>(options =>
        options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")))
    .BuildServiceProvider();

using (var scope = serviceProvider.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ShopDbContext>();


    if (context.Database.CanConnect())
    {
        Console.WriteLine("Підключення до БД встановлено успішно!");


        var product = new Product
        {
            Name = "Test Product",
            Price = 5.6m
           
        };

        var category = new Category
        {
            Name = "Test Category"
        };

    
        var productCategory = new CategoryProduct
        {
            Product = product,
            Category = category,
            Store = 14 
        };

        context.CategoryProducts.Add(productCategory);


        try 
        {
            context.SaveChanges();
            Console.WriteLine("Дані успішно збережено: Продукт + Категорія + Store 14");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка при збереженні: {ex.Message}");
        }

  
        var savedData = context.CategoryProducts
            .Include(cp => cp.Product)
            .Include(cp => cp.Category)
            .ToList();

        Console.WriteLine("\nСписок товарів у магазинах:");
        foreach (var item in savedData)
        {
            Console.WriteLine($"- Товар: {item.Product.Name} | Категорія: {item.Category.Name} | Склад: {item.Store}");
        }
    }
    else
    {
        Console.WriteLine("Не вдалося підключитися до бази даних.");
    }
}

Console.WriteLine("\nПрограма завершила роботу. Натисніть будь-яку клавішу...");
Console.ReadKey();