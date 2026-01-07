using BusinessLogic.Services;
using BusinessLogic.Payments;
using BusinessLogic.Interfaces;
using DataAccessLayer.Utilities;
using Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace StorehouseMangmentTest.UI
{
    public static class FactoryUi
    {
        public static MainUi CreateMainUi()
        {
            var userRepo = new GenericRepository<User>(FileHelper.UserPath);
            var categoryRepo = new GenericRepository<Category>(FileHelper.CategoryPath);
            var productRepo = new GenericRepository<Product>(FileHelper.ProductPath);
            var orderRepo = new GenericRepository<Order>(FileHelper.OrderPath);
            var invoiceRepo = new GenericRepository<Invoice>(FileHelper.OrderPath.Replace("Order.json", "Invoice.json"));
            var userService = new UserService(userRepo);
            var adminService = new AdminService(userRepo);
            var categoryService = new CategoryService(categoryRepo, productRepo);
            var productService = new ProductService(productRepo, categoryRepo);
            var cartService = new CartService(productService, categoryService);
            var payment = new CashPayment();
            var orderService = new OrderService(orderRepo, productRepo, invoiceRepo, cartService, payment, userRepo);
            var invoiceService = new InvoiceService(invoiceRepo);
            var reportService = new ReportService(orderRepo, productRepo,invoiceRepo);

            var userUi = new UserUi(userService, adminService);
            var categoryUi = new CategoryUi(categoryService);
            var productUi = new ProductUi(productService, categoryService);
            var cartUi = new CartUi(cartService, productService, categoryService, orderService);
            var orderUi = new OrderUi(orderService,orderRepo,productRepo,invoiceService,reportService,userRepo);
            var reportUi = new ReportsUi(reportService,categoryService);
            userService.InitializeAdmin();
            return new MainUi(userService, userUi, categoryUi, productUi, cartUi, orderUi, reportUi);
        }
    }
}   
