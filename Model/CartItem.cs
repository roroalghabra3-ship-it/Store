using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class CartItem
    {
        public int ProductId { get; set;}
        public string Name {get;set;}=string.Empty;
        public int Quantity {get; set;}
        public decimal UnitPrice {get;set;}
        public decimal TotalPrice => Quantity * UnitPrice;
    }
}
