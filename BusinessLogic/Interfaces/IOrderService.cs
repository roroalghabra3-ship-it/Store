using Model;
using System;
using System.Collections.Generic;

namespace BusinessLogic.Interfaces
{
    public interface IOrderService
    {
        IEnumerable<Order> GetAll();
        Order CreateOrderFromCart(int userId,string customerName);
        IEnumerable<Invoice> GetInvoices(DateTime from, DateTime to);
    }
}
