using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Cart
    {
        public int UserId { get; set; }
        public List<CartItem> Items { get; set; }= new List<CartItem>();
        public decimal? CartTotal => Items.Sum(i => i.TotalPrice); 
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }       
}
