using System;
using System.Collections.Generic;

namespace InventorySystem
{
    public class Order
    {
        public List<OrderLine> OrderLines { get; set; }
        public DateTime Time { get; set; }
    }
}