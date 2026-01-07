using BusinessLogic.Interfaces;
using BusinessLogic.Services;
using Model;
using Spectre.Console;
using System;
using System.Linq;

namespace StorehouseMangmentTest.UI
{
    public class OrderUi
    {
        private readonly OrderService _orderService;
        private readonly DataAccessLayer.Interfaces.IGenericRepository<Order> _orderRepo;
        private readonly DataAccessLayer.Interfaces.IGenericRepository<Product> _productRepo;
        private readonly IInvoiceService _invoiceService;
        private readonly IReportService _reportService;
        private readonly DataAccessLayer.Interfaces.IGenericRepository<User> _userRepo;
        private User? _currentUser;

        public OrderUi(OrderService orderService,
                       DataAccessLayer.Interfaces.IGenericRepository<Order> orderRepo,
                       DataAccessLayer.Interfaces.IGenericRepository<Product> productRepo,
                       IInvoiceService invoiceService,
                       IReportService reportService,
                       DataAccessLayer.Interfaces.IGenericRepository<User> userRepo)
        {
            _orderService = orderService;
            _orderRepo = orderRepo;
            _productRepo = productRepo;
            _invoiceService = invoiceService;
            _reportService = reportService;
            _userRepo = userRepo;
        }

        public void SetCurrentUser(User? user) => _currentUser = user;

        public void Show()
        {
            var option = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[green]Orders[/]")
                    .AddChoices("View All", "Back")
            );
            if (option == "View All")
            {
                var table = new Table().AddColumn("ID").AddColumn("User")
                                       .AddColumn("Total").AddColumn("CreatedAt");

                foreach (var o in _orderService.GetAll())
                {
                    table.AddRow(o.Id.ToString(), o.UserId.ToString(),
                                 o.Total.ToString("C"), o.CreatedAt.ToString());
                }
                AnsiConsole.Write(table);
                SharedUi.Pause();
            }    
        }
    }
}
