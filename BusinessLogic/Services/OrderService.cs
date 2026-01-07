using System;
using System.Collections.Generic;
using System.Linq;
using DataAccessLayer.Interfaces;
using Model;
using BusinessLogic.Exceptions;
using BusinessLogic.Interfaces;

namespace BusinessLogic.Services
{
    public class OrderService : IOrderService
    {
        private readonly IGenericRepository<Order> _orderRepo;
        private readonly IGenericRepository<Product> _productRepo;
        private readonly IGenericRepository<Invoice> _invoiceRepo;
        private readonly ICartService _cartService;
        private readonly IPayment _payment;
        private readonly IGenericRepository<User> _userRepo;

        public OrderService(IGenericRepository<Order> orderRepo,
                            IGenericRepository<Product> productRepo,
                            IGenericRepository<Invoice> invoiceRepo,
                            ICartService cartService,
                            IPayment payment,
                            IGenericRepository<User> userRepo)
        {
            _orderRepo = orderRepo;
            _productRepo = productRepo;
            _invoiceRepo = invoiceRepo;
            _cartService = cartService;
            _payment = payment;
            _userRepo = userRepo;
        }

        public IEnumerable<Order> GetAll() => _orderRepo.GetAll();

        public IEnumerable<Invoice> GetInvoices(DateTime from, DateTime to)
        {
            return _invoiceRepo.GetAll().Where(i => i.CreatedAt >= from.Date && i.CreatedAt <= to.Date.AddDays(1).AddTicks(-1));
        }

        public Order CreateOrderFromCart(int userId,string customerName)
        {
            var cart = _cartService.GetOrCreateCart(userId);
            if (cart == null || !cart.Items.Any())
                throw new InvalidOperationException("Cart is empty.");

            var orderItems = new List<OrderItem>();
            foreach (var ci in cart.Items)
            {
                var product = _productRepo.GetById(ci.ProductId);
                if (product == null)
                    throw new NoDataFoundException($"Product with id {ci.ProductId} not found.");

                if (product.Quantity < ci.Quantity)
                    throw new InvalidOperationException($"Insufficient stock for product '{product.Name}'. Requested {ci.Quantity}, available {product.Quantity}.");

                product.Quantity -= ci.Quantity;
                _productRepo.Update(product);

                orderItems.Add(new OrderItem
                {
                    ProductId = ci.ProductId,
                    ProductName = ci.Name,
                    Quantity = ci.Quantity,
                    UnitPrice = (double)ci.UnitPrice
                });
            }
            var user = _userRepo.GetById(userId);
            var order = new Order
            {
                UserId = userId,
                CustomerName = customerName,
                CreatedAt = DateTime.Now,
                Items = orderItems,
                Total = (decimal)orderItems.Sum(i => i.LineTotal)
            };
            _orderRepo.Add(order);
            var paidAmount = new Money(order.Total, "SY");
            var invoice = _payment.ProcessPayment(order, paidAmount);
            _invoiceRepo.Add(invoice);
            _cartService.ClearCart(userId);
            return order;
        }
    }
}
