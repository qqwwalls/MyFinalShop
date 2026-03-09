using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.IO;
using System.Collections.Generic;
using Shop.Domain;
using Shop.App.Repositories;
using Shop.App.Services;

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json")
    .Build();

var connectionString = configuration.GetConnectionString("MSSQLConnection");

var options = new DbContextOptionsBuilder<ShopDbContext>()
    .UseSqlServer(connectionString)
    .Options;

using var context = new ShopDbContext(options);

var productRepo = new ProductRepository(context);
var orderRepo = new OrderRepository(context);

var productService = new ProductService(productRepo);
var orderService = new OrderService(orderRepo);

productService.RunTrackingDemo();
productService.RunNoTrackingDemo();