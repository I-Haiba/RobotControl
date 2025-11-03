using System.Collections.Generic;

namespace InventorySystem
{
    public class Customer
    {
        public string Name { get; set; }
        public List<Order> Orders { get; set; } = new();

        public void CreateOrder(List<Order> orderBook, Order order)
        {
            Orders.Add(order);
            orderBook.Add(order);
        }
    }
}