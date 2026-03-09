using Shop.App.Repositories;
using System;
using System.Collections.Generic;

namespace Shop.App.Services;

public class OrderService
{
    private readonly OrderRepository _orderRepository;

    public OrderService(OrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public void PlaceOrder(List<(int prodId, int qty)> items)
    {
        try 
        {
            _orderRepository.CreateOrderWithTransaction(items);
            Console.WriteLine("✅ Order placed successfully");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Order error: {ex.Message}");
        }
    }
}