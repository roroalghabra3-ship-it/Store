using Model;
using System;
using System.Collections.Generic;

namespace BusinessLogic.Interfaces
{
    public interface IInvoiceService
    {
        IEnumerable<Invoice> GetAll();
        Invoice GetById(int id);
        IEnumerable<Invoice> GetByDateRange(DateTime from, DateTime to);
        IEnumerable<Invoice> GetByUser(int userId);
        string ExportToCsv(IEnumerable<Invoice> invoices);
    }
}
