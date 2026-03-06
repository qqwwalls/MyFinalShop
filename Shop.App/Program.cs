using Microsoft.EntityFrameworkCore;
using Shop.Domain;
using Shop.Domain.Entities;

var options = new DbContextOptionsBuilder<ShopDbContext>()
    .UseSqlServer("Твій_Рядок_Підключення_Тут") 
    .Options;

using var context = new ShopDbContext(options);

async Task CreateOrder(ShopDbContext db, List<(int prodId, int qty)> itemsToBuy)
{
    using var transaction = await db.Database.BeginTransactionAsync();

    try
    {
        Console.WriteLine("--- Початок оформлення замовлення ---");
        
        var order = new Order { OrderDate = DateTime.UtcNow };
        db.Orders.Add(order);
        await db.SaveChangesAsync();

        foreach (var item in itemsToBuy)
        {
            var product = await db.Products.FindAsync(item.prodId);

            if (product == null || product.Store < item.qty)
            {
                throw new Exception($"ТРАНЗАКЦІЯ СКАСОВАНА: Недостатньо товару {product?.Name ?? "ID " + item.prodId} на складі!");
            }

            product.Store -= item.qty;

            db.OrderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.qty,
                OrderId = order.Id
            });
        }

        await db.SaveChangesAsync();
        
        await transaction.CommitAsync();
        Console.WriteLine("✅ Замовлення успішно створено! Склад оновлено.");
    }
    catch (Exception ex)
    {
        await transaction.RollbackAsync();
        Console.WriteLine($"❌ {ex.Message}");
    }
}

var myCart = new List<(int, int)> { (1, 2), (2, 1) };
await CreateOrder(context, myCart);