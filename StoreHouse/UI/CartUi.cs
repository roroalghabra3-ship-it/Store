using BusinessLogic.Services;
using Model;
using Spectre.Console;
using System;
using System.Linq;
using Utilities;

namespace StorehouseMangmentTest.UI
{
    public class CartUi
    {
        private readonly CartService _cartService;
        private readonly ProductService _productService;
        private readonly CategoryService _categoryService;
        private readonly OrderService _orderService;
        public User? CurrentUser { get; private set; }
        public CartUi(CartService cartService, ProductService productService, CategoryService categoryService, OrderService orderService)
        {
            _cartService = cartService;
            _productService = productService;
            _categoryService = categoryService;
            _orderService = orderService;
        }
        public void SetCurrentUser(User? user) => CurrentUser = user;

        public void Show()
        {
            while (true)
            {
                Console.Clear();

                var option = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[cyan]Cart[/]")
                        .AddChoices("View", "Add Item", "Update Item", "Remove Item", "Checkout", "Back")
                );

                switch (option)
                {
                    case "View":
                        UiExecutor.Run(View);
                        break;

                    case "Add Item":
                        UiExecutor.Run(AddItem);
                        break;

                    case "Update Item":
                        UiExecutor.Run(UpdateItem);
                        break;

                    case "Remove Item":
                        UiExecutor.Run(RemoveItem);
                        break;

                    case "Checkout":
                        UiExecutor.Run(Checkout);
                        break;

                    case "Back":
                        return;
                }
            }
        }

        private void View()
        {
            var userId = EnsureUserId();
            if (userId == null) return;

            var cart = _cartService.GetOrCreateCart(userId.Value);

            var table = new Table().AddColumn("Product").AddColumn("Qty").AddColumn("Price").AddColumn("Total");
            foreach (var it in cart.Items)
            {
                table.AddRow(it.Name, it.Quantity.ToString(), it.UnitPrice.ToString("C"), it.TotalPrice.ToString("C"));
            }

            AnsiConsole.Write(table);
            SharedUi.Pause();
        }

        private void AddItem()
        {
            var userId = EnsureUserId();
            if (userId == null) return;

            var products = _productService.GetAllProducts();
            if (!products.Any())
            {
                AnsiConsole.MarkupLine("[red]No products available[/]");
                SharedUi.Pause();
                return;
            }

            var selected = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select product")
                    .AddChoices(products.Select(p => $"{p.Id} - {p.Name} ({p.Quantity} in stock)"))
            );

            var productId = int.Parse(selected.Split('-')[0].Trim());
            var qty = AnsiConsole.Ask<int>("Quantity:");

            _cartService.AddItem(productId, userId.Value, qty);
            SharedUi.Success("Item added to cart");
        }

        private void UpdateItem()
        {
            var userId = EnsureUserId();
            if (userId == null) return;

            var cart = _cartService.GetOrCreateCart(userId.Value);
            if (!cart.Items.Any())
            {
                AnsiConsole.MarkupLine("[red]Cart is empty[/]");
                SharedUi.Pause();
                return;
            }

            var selected = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select item to update")
                    .AddChoices(cart.Items.Select(i => $"{i.ProductId} - {i.Name} ({i.Quantity})"))
            );

            var productId = int.Parse(selected.Split('-')[0].Trim());
            var qty = AnsiConsole.Ask<int>("New quantity:");

            _cartService.UpdateItem(userId.Value, productId, qty);
            SharedUi.Success("Cart updated");
        }

        private void RemoveItem()
        {
            var userId = EnsureUserId();
            if (userId == null) return;

            var cart = _cartService.GetOrCreateCart(userId.Value);
            if (!cart.Items.Any())
            {
                AnsiConsole.MarkupLine("[red]Cart is empty[/]");
                SharedUi.Pause();
                return;
            }

            var selected = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select item to remove")
                    .AddChoices(cart.Items.Select(i => $"{i.ProductId} - {i.Name} ({i.Quantity})"))
            );

            var productId = int.Parse(selected.Split('-')[0].Trim());
            var confirm = AnsiConsole.Confirm("Remove item from cart?");
            if (!confirm) return;

            _cartService.RemoveItem(productId, userId.Value);
            SharedUi.Success("Item removed from cart");
        }

        private void Checkout()
        {
            var userId = EnsureUserId();
            if (userId == null) return;

            var customerName = AnsiConsole.Ask<string>("Enter customer name:");
            var confirm = AnsiConsole.Confirm($"Proceed to checkout for {customerName}?");
            if (!confirm) return;

            var order = _orderService.CreateOrderFromCart(userId.Value, customerName);
            SharedUi.Success($"Order created (ID: {order.Id}) Total: {order.Total:C}");
        }
        private int? EnsureUserId()
        {
            if (CurrentUser != null)
                return CurrentUser.Id;
            var ok = AnsiConsole.Confirm("No user selected. Do you want to enter a User ID manually?");
            if (!ok) return null;
            return AnsiConsole.Ask<int>("User ID:");
        }
    }
}
