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
        options.UseSqlServer(configuration.GetConnectionString("MSSQLConnection")))
    .BuildServiceProvider();

using var scope = serviceProvider.CreateScope();
var context = scope.ServiceProvider.GetRequiredService<ShopDbContext>();

Console.WriteLine("--- Тест валідації Data Annotations ---");

try
{
    
    Console.WriteLine("\nСпроба додати продукт з ціною 0...");
    var p = new Product { Name = "Безкоштовний сир", Price = 0m };
    context.Products.Add(p);
    context.SaveChanges(); 
}
catch (Exception ex)
{
    Console.WriteLine($"Помилка валідації ціни: {ex.InnerException?.Message ?? ex.Message}");
}

try
{

    Console.WriteLine("\nСпроба додати OrderItem з кількістю 9999...");
    var item = new OrderItem { Quantity = 9999 };
    context.OrderItems.Add(item);
    context.SaveChanges();
}
catch (Exception ex)
{
    Console.WriteLine($"Помилка валідації кількості: {ex.InnerException?.Message ?? ex.Message}");
}

Console.WriteLine("\nНатисніть будь-яку клавішу...");
Console.ReadKey();