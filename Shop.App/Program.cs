using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Shop.Domain;
using Shop.Domain.Entities;
using BCrypt.Net;

var config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json")
    .Build();

var connectionString = config.GetConnectionString("MSSQLConnection");

var optionsBuilder = new DbContextOptionsBuilder<ShopDbContext>();
optionsBuilder.UseSqlServer(connectionString);

using (var db = new ShopDbContext(optionsBuilder.Options))
{
    Console.WriteLine("===== СИСТЕМА SHOP (Arch Linux Edition) =====");
    Console.WriteLine("1. Реєстрація нового користувача");
    Console.WriteLine("2. Перегляд списку користувачів");
    Console.Write("\nОберіть дію: ");
    
    string choice = Console.ReadLine() ?? "";

    if (choice == "1")
    {
        Console.WriteLine("\n--- РЕЄСТРАЦІЯ ---");
        
        Console.Write("Логін: ");
        string username = Console.ReadLine() ?? "";

        Console.Write("Email: ");
        string email = Console.ReadLine() ?? "";

        Console.Write("Ім'я: ");
        string firstName = Console.ReadLine() ?? "";

        Console.Write("Прізвище: ");
        string lastName = Console.ReadLine() ?? "";

        Console.Write("Пароль: ");
        string password = Console.ReadLine() ?? "";

        string passwordHash = BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);

        var newUser = new User
        {
            Username = username,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            PasswordHash = passwordHash,
            Role = UserRole.Customer 
        };

        try
        {
            db.Users.Add(newUser);
            db.SaveChanges();
            Console.WriteLine("\n[УСПІХ] Користувач успішно зареєстрований!");
            Console.WriteLine($"Дата створення (з БД): {newUser.CreatedAt}");
        }
        catch (DbUpdateException ex)
        {

            Console.WriteLine("\n[ПОМИЛКА БАЗИ ДАНИХ]");
            Console.WriteLine($"Деталі: {ex.InnerException?.Message ?? ex.Message}");
            Console.WriteLine("Можливі причини: такий Email вже існує або ім'я порожнє.");
        }
    }
    else if (choice == "2")
    {
        Console.WriteLine("\n--- СПИСОК КОРИСТУВАЧІВ ---");
        var users = db.Users.AsNoTracking().ToList();

        if (users.Count == 0)
        {
            Console.WriteLine("База даних порожня.");
        }
        else
        {
            Console.WriteLine("------------------------------------------------------------------");
            Console.WriteLine($"{"ID",-3} | {"Логін",-12} | {"Роль",-10} | {"Дата створення",-20}");
            Console.WriteLine("------------------------------------------------------------------");
            foreach (var user in users)
            {
                Console.WriteLine($"{user.Id,-3} | {user.Username,-12} | {user.Role,-10} | {user.CreatedAt,-20}");
            }
        }
    }
}

Console.WriteLine("\nНатисніть будь-яку клавішу для завершення...");
Console.ReadKey();