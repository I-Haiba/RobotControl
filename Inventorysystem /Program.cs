using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InventorySystem
{
    public class Program
    {
        public static async Task Main()
        {
            var robot = new ItemSorterRobot();
            var OrderBook = new List<Order>();

            var item1 = new Item { Name = "M3 screw", PricePerUnit = 1, InventoryLocation = 1 };
            var item2 = new Item { Name = "M3 nut", PricePerUnit = 1.5m, InventoryLocation = 2 };
            var item3 = new Item { Name = "pen", PricePerUnit = 1, InventoryLocation = 3 };

            var orderLine1 = new OrderLine { Item = item1, Quantity = 1 };
            var orderLine2 = new OrderLine { Item = item2, Quantity = 2 };
            var orderLine3 = new OrderLine { Item = item3, Quantity = 1 };

            var order1 = new Order
            {
                OrderLines = new List<OrderLine> { orderLine1, orderLine2, orderLine3 },
                Time = DateTime.Now
            };

            var customer = new Customer { Name = "Ramanda" };
            customer.CreateOrder(OrderBook, order1);

            Console.WriteLine("Processing order...");

            foreach (var orderLine in order1.OrderLines)
            {
                for (int i = 0; i < orderLine.Quantity; i++)
                {
                    Console.WriteLine($"Picking up {orderLine.Item.Name} (box {orderLine.Item.InventoryLocation})");
                    robot.PickUp(orderLine.Item.InventoryLocation);
                    await Task.Delay(9500);
                }
            }

            Console.WriteLine("Order complete! Shipment box ready.");
        }
    }
}