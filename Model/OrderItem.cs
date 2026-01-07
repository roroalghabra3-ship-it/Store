using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class OrderItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public double UnitPrice { get; set; }
        public int Quantity { get; set; }
        public double LineTotal => UnitPrice * Quantity;
    }
}   
    