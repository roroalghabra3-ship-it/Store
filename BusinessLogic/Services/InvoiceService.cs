using BusinessLogic.Interfaces;
using DataAccessLayer.Interfaces;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessLogic.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IGenericRepository<Invoice> _invoiceRepo;

        public InvoiceService(IGenericRepository<Invoice> invoiceRepo)
        {
            _invoiceRepo = invoiceRepo;
        }

        public IEnumerable<Invoice> GetAll() => _invoiceRepo.GetAll();

        public Invoice GetById(int id) => _invoiceRepo.GetById(id);

        public IEnumerable<Invoice> GetByDateRange(DateTime from, DateTime to)
        {
            return _invoiceRepo.GetAll().Where(i => i.CreatedAt >= from.Date && i.CreatedAt <= to.Date.AddDays(1).AddTicks(-1));
        }
        public IEnumerable<Invoice> GetByUser(int userId)
        {
            return _invoiceRepo.GetAll().Where(i => i.UserId == userId);
        }

        
        public string ExportToCsv(IEnumerable<Invoice> invoices)
        {
            var sb = new StringBuilder();
            sb.AppendLine("InvoiceId,OrderId,UserId,CreatedAt,Total,Items");
            foreach (var inv in invoices)
            {
                var items = string.Join("|", inv.Items.Select(it => $"{it.ProductId}:{it.ProductName}:{it.Quantity}:{it.UnitPrice}"));
                sb.AppendLine($"{inv.Id},{inv.OrderId},{inv.UserId},{inv.CreatedAt:O},{inv.Total},{items}");
            }
            return sb.ToString();
        }

    }
}
