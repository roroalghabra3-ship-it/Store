using BusinessLogic.Interfaces;
using BusinessLogic.Services;
using Model;
using Spectre.Console;
using System;
using Utilities;

namespace StorehouseMangmentTest.UI
{
    public class ReportsUi
    {
        private readonly IReportService _reportService;
        private readonly CategoryService _categoryService;
        private User? _currentUser;
        public ReportsUi(IReportService reportService, CategoryService categoryService)
        {
            _reportService = reportService;
            _categoryService = categoryService;
        }
        public void SetCurrentUser(User? user) => _currentUser = user;
        public void Show()
        {
            if (_currentUser?.Role != Role.Admin)
            {
                AnsiConsole.MarkupLine("[red]Only admin can access reports[/]");
                SharedUi.Pause();
                return;
            }

            var option = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[blue]Reports[/]")
                    .AddChoices("Sales Report", "Customer Invoices", "Back")
            );

            switch (option)
            {
                case "Sales Report":
                    UiExecutor.Run(ShowSalesReport);
                    break;

                case "Customer Invoices":
                   UiExecutor.Run(ShowCustomerInvoices);
                    break;

                case "Back":
                    return;
            }
        }
        private void ShowSalesReport()
        {
            var from = AnsiConsole.Ask<DateTime>("From (yyyy-mm-dd):");
            var to = AnsiConsole.Ask<DateTime>("To (yyyy-mm-dd):");

            if (from > to)
            {
                AnsiConsole.MarkupLine("[red]From date cannot be after To date[/]");
                SharedUi.Pause();
                return;
            }

            to = to.Date.AddDays(1).AddTicks(-1);
            int? catId = null;

            if (AnsiConsole.Confirm("Filter by category?"))
            {
                var categories = _categoryService.GetAllCategories();
                if (!categories.Any())
                {
                    AnsiConsole.MarkupLine("[red]No categories available[/]");
                    SharedUi.Pause();
                    return;
                }

                var selectedCategory = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Select category")
                        .AddChoices(categories.Select(c => c.Name))
                );

                var selectedCat = categories
                    .Find(c => c.Name.Equals(selectedCategory, StringComparison.OrdinalIgnoreCase));

                if (selectedCat != null)
                    catId = selectedCat.Id;
            }

            var report = _reportService.GenerateSalesReport(from, to, catId);

            if (string.IsNullOrWhiteSpace(report))
            {
                AnsiConsole.MarkupLine("[yellow]No sales found for the selected period/category[/]");
                SharedUi.Pause();
                return;
            }
            AnsiConsole.Write(new Rule("Sales Report"));
            AnsiConsole.Write(report);
            SharedUi.Pause();
        }
        private void ShowCustomerInvoices()
        {
            var customerName = AnsiConsole.Ask<string>("Enter customer name to search:");
            var report = _reportService.GenerateInvoiceReport(customerName);

            if (string.IsNullOrWhiteSpace(report))
            {
                AnsiConsole.MarkupLine("[yellow]No invoices found for this customer[/]");
                SharedUi.Pause();
                return;
            }
            AnsiConsole.Write(new Rule($"Invoices for {customerName}"));
            AnsiConsole.Write(report);
            SharedUi.Pause();
        }
    }
}
