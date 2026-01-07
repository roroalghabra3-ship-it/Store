using BusinessLogic.Services;
using Model;
using Spectre.Console;
using System;
using System.Linq;
using Utilities;

namespace StorehouseMangmentTest.UI
{
    public class ProductUi
    {
        private readonly ProductService _productService;
        private readonly CategoryService _categoryService;
        private User? _currentUser;

        public ProductUi(ProductService productService, CategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public void SetCurrentUser(User? user) => _currentUser = user;

        public void Show()
        {
            if (!_categoryService.GetAllCategories().Any())
            {
                AnsiConsole.MarkupLine("[red]You must add categories first[/]");
                SharedUi.Pause();
                return;
            }

            var option = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[blue]Product Management[/]")
                    .AddChoices("Add", "View", "Edit", "Delete", "Back")
            );

            switch (option)
            {
                case "Add":
                    UiExecutor.Run(Add);
                    break;
                case "View":
                    UiExecutor.Run(View);
                    break;
                case "Edit":
                    UiExecutor.Run(Edit);
                    break;
                case "Delete":
                    UiExecutor.Run(Delete);
                    break;
                case "Back":
                    return;
            }
        }

        private void Add()
        {
            var categories = _categoryService.GetAllCategories();
            if (!categories.Any())
            {
                AnsiConsole.MarkupLine("[red]You must add categories first[/]");
                SharedUi.Pause();
                return;
            }

            var selectedCategory = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[yellow]Select category first[/]")
                    .AddChoices(categories.Select(c => $"{c.Id} - {c.Name}"))
                    .AddChoices("Cancel")
            );

            if (selectedCategory == "Cancel") return;

            var categoryId = int.Parse(selectedCategory.Split('-')[0].Trim());
            var name = AnsiConsole.Ask<string>("Product name:");
            var price = AnsiConsole.Ask<decimal>("Price:");
            var quantity = AnsiConsole.Ask<int>("Quantity:");

            _productService.AddProduct(new Product(name, price, quantity), categoryId);
            SharedUi.Success("Product added successfully");
        }

        private void View()
        {
            var table = new Table()
                .AddColumn("ID")
                .AddColumn("Name")
                .AddColumn("Price")
                .AddColumn("Qty")
                .AddColumn("Category");

            foreach (var p in _productService.GetAllProducts())
            {
                var cat = _categoryService.GetAllCategories().FirstOrDefault(c => c.Id == p.CategoryId);
                table.AddRow(p.Id.ToString(), p.Name, p.Price.ToString("C"), p.Quantity.ToString(), cat?.Name ?? "");
            }

            AnsiConsole.Write(table);
            SharedUi.Pause();
        }

        private void Edit()
        {
            var products = _productService.GetAllProducts();
            if (!products.Any())
            {
                AnsiConsole.MarkupLine("[red]No products to edit[/]");
                SharedUi.Pause();
                return;
            }

            var selected = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select product to edit")
                    .AddChoices(products.Select(p => $"{p.Id} - {p.Name} ({p.Quantity} in stock)"))
            );

            var id = int.Parse(selected.Split('-')[0].Trim());
            var existing = products.First(p => p.Id == id);

            var name = AnsiConsole.Ask<string>($"Name ({existing.Name}):", existing.Name);
            var price = AnsiConsole.Ask<decimal>($"Price ({existing.Price}):", existing.Price);
            var qty = AnsiConsole.Ask<int>($"Quantity ({existing.Quantity}):", existing.Quantity);

            var updated = new Product(name, price, qty, existing.CategoryId);
            var ok = _productService.UpdateProduct(id, updated);

            if (ok)
                SharedUi.Success("Product updated");
            else
                AnsiConsole.MarkupLine("[red]Update failed[/]");
        }

        private void Delete()
        {
            var products = _productService.GetAllProducts();
            if (!products.Any())
            {
                AnsiConsole.MarkupLine("[red]No products to delete[/]");
                SharedUi.Pause();
                return;
            }

            var selected = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select product to delete")
                    .AddChoices(products.Select(p => $"{p.Id} - {p.Name} ({p.Quantity} in stock)"))
            );

            var id = int.Parse(selected.Split('-')[0].Trim());
            var confirm = AnsiConsole.Confirm("Are you sure you want to delete this product?");
            if (!confirm) return;

            _productService.DeleteProduct(id);
            SharedUi.Success("Product deleted successfully");
        }
    }
}
