using System;
using System.Collections.Generic;
using Model;

namespace BusinessLogic.Interfaces
{
    public interface IReportService
    {
        string GenerateSalesReport(DateTime from, DateTime to, int? categoryId = null);
        string GenerateInvoiceReport(string customerName);
    }
}
