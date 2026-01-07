using System;
using System.Text;
using System.Linq;
using DataAccessLayer.Interfaces;
using Model;
using BusinessLogic.Interfaces;

namespace BusinessLogic.Services
{
    public  class ReportService : IReportService
    {
        private readonly IGenericRepository<Order> _orderRepo;
        private readonly IGenericRepository<Product> _productRepo;
        private readonly IGenericRepository<Invoice> _invoiceRepo;
        public ReportService(
            IGenericRepository<Order> orderRepo,
            IGenericRepository<Product> productRepo,
            IGenericRepository<Invoice> invoiceRepo)
        {
            _orderRepo = orderRepo;
            _productRepo = productRepo;
            _invoiceRepo = invoiceRepo;
        }
        public string GenerateSalesReport(DateTime from, DateTime to, int? categoryId = null)
        {
            var orders = _orderRepo.GetAll()
                .Where(o => o.CreatedAt >= from && o.CreatedAt <= to);
            var sb = new StringBuilder();
            sb.AppendLine("Sales Report");
            sb.AppendLine($"From: {from:yyyy-MM-dd} To: {to:yyyy-MM-dd}");
            sb.AppendLine(new string('-', 60));
            decimal total = 0;
            foreach (var order in orders)
            {
                foreach (var item in order.Items)
                {
                    var product = _productRepo.GetById(item.ProductId);
                    if (categoryId.HasValue && product.CategoryId != categoryId.Value)
                        continue;
                    sb.AppendLine($"Order {order.Id}: {product.Name} x {item.Quantity} @ {item.UnitPrice:C} = {item.LineTotal:C}");
                    total += (decimal)item.LineTotal;
                }
            }
            sb.AppendLine(new string('-', 60));
            sb.AppendLine($"Total Sales: {total:C}");
            return sb.ToString();
        }
        public string GenerateInvoiceReport(string customerName)
        {
            var matchingOrders = _orderRepo.GetAll()
                .Where(o => !string.IsNullOrWhiteSpace(o.CustomerName) &&
                            o.CustomerName.Contains(customerName, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (!matchingOrders.Any())
                return string.Empty;

            var sb = new StringBuilder();
            sb.AppendLine($"Invoices for customer matching: {customerName}");
            sb.AppendLine(new string('-', 80));

            foreach (var order in matchingOrders)
            {
                var invoices = _invoiceRepo.GetAll()
                    .Where(i => i.OrderId == order.Id)
                    .ToList();

                if (!invoices.Any())
                {
                    sb.AppendLine($"Order ID: {order.Id} has no invoice yet.");
                    sb.AppendLine(new string('-', 80));
                    continue;
                }

                foreach (var inv in invoices)
                {
                    sb.AppendLine($"Invoice ID: {inv.Id} | Order ID: {inv.OrderId} | Total: {inv.Total:C} | Date: {inv.CreatedAt:yyyy-MM-dd HH:mm}");
                    sb.AppendLine("Items:");
                    foreach (var item in inv.Items)
                    {
                        sb.AppendLine($"  - {item.ProductName} x {item.Quantity} @ {item.UnitPrice:C} = {item.LineTotal:C}");
                    }
                    sb.AppendLine(new string('-', 80));
                }
            }
            return sb.ToString();
        }
    }
}
