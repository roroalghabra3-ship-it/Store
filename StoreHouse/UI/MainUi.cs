using BusinessLogic.Services;
using DataAccessLayer.Utilities;
using Model;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace StorehouseMangmentTest.UI
{
    public class MainUi
    {
        private readonly UserService _userService;
        private readonly UserUi _userUi;
        private readonly CategoryUi _categoryUi;
        private readonly ProductUi _productUi;
        private readonly CartUi _cartUi;
        private readonly OrderUi _orderUi;
        private readonly ReportsUi _reportsUi;

        private User? _currentUser;

        public MainUi(UserService userService, UserUi userUi, CategoryUi categoryUi, ProductUi productUi, CartUi cartUi, OrderUi orderUi, ReportsUi reportsUi   )
        {
            _userService = userService;
            _userUi = userUi;
            _categoryUi = categoryUi;
            _productUi = productUi;
            _cartUi = cartUi;
            _orderUi = orderUi;
            _reportsUi = reportsUi;
        }

        public void Run()
        {
            SplashUi.ShowSplashScreen();
            while (true)
            {
                Console.Clear();
                NeonTitleUi.Draw();

                if (_currentUser == null)
                {
                    var loginOption = AnsiConsole.Prompt(
                        new SelectionPrompt<string>()
                            .Title("[yellow]Please choose[/]")
                            .AddChoices("Login", "Exit")
                    );
                    if (loginOption == "Exit") return;
                    if (loginOption == "Login")
                    {
                        var username = AnsiConsole.Ask<string>("Username (email):");
                        var password = AnsiConsole.Prompt(new TextPrompt<string>("Password:").Secret());
                        var user = _userService.Login(new Login { UserName = username, Password = password });
                        if (user == null)
                        {
                            AnsiConsole.MarkupLine("[red]Login failed[/]");
                            SharedUi.Pause();
                            continue; 
                        }
                        _currentUser = user;
                        _userUi.SetCurrentUser(_currentUser);
                        _categoryUi.SetCurrentUser(_currentUser);
                        _productUi.SetCurrentUser(_currentUser);
                        _cartUi.SetCurrentUser(_currentUser);
                        _orderUi.SetCurrentUser(_currentUser);
                        continue;
                    }
                }
                Console.Clear();
                NeonTitleUi.Draw();
                AnsiConsole.MarkupLine($"[green]Logged in as:[/] {_currentUser.Email} ({_currentUser.Role})");

                var choices = new List<string>();
                if (_currentUser != null && _currentUser.Role == Role.Admin)
                    choices.Add("User Management");
                choices.Add("Category Management");
                choices.Add("Product Management");
                choices.Add("Point Of Sale");
                choices.Add("Orders");
                if (_currentUser != null && _currentUser.Role == Role.Admin)
                    choices.Add("Report");
                choices.Add("Logout");
                choices.Add("Exit");
                var option = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[yellow]Main Menu[/]")
                        .AddChoices(choices)
                );
                switch (option)
                {
                    case "User Management":
                        _userUi.Show();
                        break;
                    case "Category Management":
                        _categoryUi.Show();
                        break;
                    case "Product Management":
                        _productUi.Show();
                        break;
                    case "Point Of Sale":
                        _cartUi.Show();
                        break;
                    case "Orders":
                        _orderUi.Show();
                        break;
                    case "Logout":
                        _currentUser = null;
                        _userUi.SetCurrentUser(null);
                        _categoryUi.SetCurrentUser(null);
                        _productUi.SetCurrentUser(null);
                        _cartUi.SetCurrentUser(null);
                        _orderUi.SetCurrentUser(null);
                        break;
                    case "Report":
                        _reportsUi.SetCurrentUser(_currentUser);
                        _reportsUi.Show();
                        break;

                    case "Exit":
                        return;

                }
            }
        }
    }
}


