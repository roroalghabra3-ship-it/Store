using BusinessLogic.Services;
using Model;
using Spectre.Console;
using System;
using System.Linq;
using Utilities;

namespace StorehouseMangmentTest.UI
{
    public class CategoryUi
    {
        private readonly CategoryService _categoryService;
        private User? _currentUser;

        public CategoryUi(CategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public void SetCurrentUser(User? user) => _currentUser = user;

        public void Show()
        {
            var option = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[green]Category Management[/]")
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
            var name = AnsiConsole.Ask<string>("Category name:");
            _categoryService.AddCategory(new Category(name));
            SharedUi.Success("Category added successfully");
        }

        private void View()
        {
            var table = new Table().AddColumn("ID").AddColumn("Name").AddColumn("CreatedAt").AddColumn("UpdatedAt");

            foreach (var c in _categoryService.GetAllCategories())
                table.AddRow(c.Id.ToString(), c.Name, c.CreatedAt.ToString(), c.UpdatedAt.ToString());

            AnsiConsole.Write(table);
            SharedUi.Pause();
        }

        private void Edit()
        {
            var categories = _categoryService.GetAllCategories().ToList();
            if (!categories.Any())
            {
                AnsiConsole.MarkupLine("[red]No categories to edit[/]");
                SharedUi.Pause();
                return;
            }

            var selected = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select category to edit")
                    .AddChoices(categories.Select(c => $"{c.Id} - {c.Name}"))
            );

            var categoryId = int.Parse(selected.Split('-')[0].Trim());
            var existing = categories.First(c => c.Id == categoryId);
            var name = AnsiConsole.Ask<string>($"Name ({existing.Name}):");
            var updated = new Category(string.IsNullOrWhiteSpace(name) ? existing.Name : name);

            var ok = _categoryService.UpdateCategory(categoryId, updated);
            if (ok)
                SharedUi.Success("Category updated");
            else
                AnsiConsole.MarkupLine("[red]Update failed[/]");
        }

        private void Delete()
        {
            if (_currentUser == null || _currentUser.Role != Role.Admin)
            {
                AnsiConsole.MarkupLine("[red]Only admin can delete categories[/]");
                SharedUi.Pause();
                return;
            }

            var categories = _categoryService.GetAllCategories();
            if (!categories.Any())
            {
                AnsiConsole.MarkupLine("[red]No categories to delete[/]");
                SharedUi.Pause();
                return;
            }

            var selected = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[red]Select category to delete[/]")
                    .AddChoices(categories.Select(c => $"{c.Id} - {c.Name}"))
            );

            var id = int.Parse(selected.Split('-')[0].Trim());
            var confirm = AnsiConsole.Confirm("Are you sure you want to delete this category?");
            if (!confirm) return;

            _categoryService.DeleteCategory(id);
            SharedUi.Success("Category deleted successfully");
        }
    }
}
