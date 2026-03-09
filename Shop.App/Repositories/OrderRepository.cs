using Shop.Domain;
using Shop.Domain.Entities;
using System;
using System.Collections.Generic;

namespace Shop.App.Repositories;

public class OrderRepository
{
    private readonly ShopDbContext _context;

    public OrderRepository(ShopDbContext context)
    {
        _context = context;
    }

    public void CreateOrderWithTransaction(List<(int prodId, int qty)> items)
    {
        using var transaction = _context.Database.BeginTransaction();
        try
        {
            var order = new Order { OrderDate = DateTime.Now };
            _context.Orders.Add(order);
            _context.SaveChanges();

            foreach (var item in items)
            {
                Product? product = _context.Products.Find(item.prodId);
                
                if (product == null)
                {
                    throw new Exception($"Product with ID {item.prodId} not found");
                }

                if (product.Store < item.qty)
                {
                    throw new Exception($"Not enough stock for {product.Name}");
                }

                product.Store -= item.qty;
                
                _context.OrderItems.Add(new OrderItem { 
                    ProductId = product.Id, 
                    Quantity = item.qty, 
                    OrderId = order.Id 
                });
            }

            _context.SaveChanges();
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}