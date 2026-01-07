using BusinessLogic.Interfaces;
using Model;
using System;

namespace BusinessLogic.Payments
{
    public class CashPayment : IPayment
    {
        public Invoice ProcessPayment(Order order, Money paidAmount)
        {
            if (paidAmount.Amount < order.Total) throw new InvalidOperationException("Paid amount is less than order total");
            return new Invoice
            {
                OrderId = order.Id,
                UserId = order.UserId,
                CustomerName = order.CustomerName,
                Items = order.Items,
                Total = order.Total,
                CreatedAt = DateTime.Now
            };
        }
    }
}
