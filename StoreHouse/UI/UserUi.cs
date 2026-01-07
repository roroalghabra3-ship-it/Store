using BusinessLogic.Services;
using Model;
using Spectre.Console;
using System;
using System.Linq;
using Utilities;

namespace StorehouseMangmentTest.UI
{
    public class UserUi
    {
        private readonly UserService _userService;
        private readonly AdminService _adminService;
        private User? _currentUser;
        public UserUi(UserService userService, AdminService adminService)
        {
            _userService = userService;
            _adminService = adminService;
        }
        public void SetCurrentUser(User? user) => _currentUser = user;
        public void Show()
        {
            var option = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[magenta]User Management[/]")
                    .AddChoices("Add", "View", "Edit", "Toggle Active Status", "Delete", "Back")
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
                case "Toggle Active Status":
                    UiExecutor.Run(ToggleActiveStatus);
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
            var email = AnsiConsole.Ask<string>("Email:");
            var name = AnsiConsole.Ask<string>("Name:");
            var phone = AnsiConsole.Ask<string>("Phone:");
            var password = AnsiConsole.Prompt(new TextPrompt<string>("Password:").Secret());

            _userService.Register(new User
            {
                Name = name,
                Email = email,
                PhoneNumber = phone,
                Password = password,
            });

            SharedUi.Success("User added successfully");
        }

        private void View()
        {
            var table = new Table()
                .AddColumn("ID")
                .AddColumn("Email")
                .AddColumn("Phone")
                .AddColumn("Role")
                .AddColumn("Active");

            foreach (var u in _adminService.GetAllUsers())
                table.AddRow(u.Id.ToString(), u.Email, u.PhoneNumber, u.Role.ToString(), u.IsActive.ToString());

            AnsiConsole.Write(table);
            SharedUi.Pause();
        }

        private void Edit()
        {
            if (_currentUser == null || _currentUser.Role != Role.Admin)
            {
                AnsiConsole.MarkupLine("[red]Only admin can edit users[/]");
                SharedUi.Pause();
                return;
            }

            var users = _adminService.GetAllUsers().ToList();
            if (!users.Any())
            {
                AnsiConsole.MarkupLine("[red]No users available[/]");
                SharedUi.Pause();
                return;
            }

            var selected = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select user to edit")
                    .AddChoices(users.Select(u => $"{u.Id} - {u.Email} ({u.PhoneNumber})"))
            );

            var id = int.Parse(selected.Split('-')[0].Trim());
            var user = _adminService.GetUserById(id);
            if (user == null)
            {
                AnsiConsole.MarkupLine("[red]User not found[/]");
                SharedUi.Pause();
                return;
            }
            var name = AnsiConsole.Ask<string>($"Name ({user.Name}):");
            var email = AnsiConsole.Ask<string>($"Email ({user.Email}):");
            var phone = AnsiConsole.Ask<string>($"Phone ({user.PhoneNumber}):");
            user.Email = string.IsNullOrWhiteSpace(email) ? user.Email : email;
            user.PhoneNumber = string.IsNullOrWhiteSpace(phone) ? user.PhoneNumber : phone;

            _adminService.UpdateUser(user);
            SharedUi.Success("User updated");
        }

        private void ToggleActiveStatus()
        {
            if (_currentUser == null || _currentUser.Role != Role.Admin)
            {
                AnsiConsole.MarkupLine("[red]Only admin can change employee status[/]");
                SharedUi.Pause();
                return;
            }

            var employees = _adminService.GetAllUsers().Where(u => u.Role == Role.Employee).ToList();
            if (!employees.Any())
            {
                AnsiConsole.MarkupLine("[red]No employees available[/]");
                SharedUi.Pause();
                return;
            }

            var selected = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select employee to toggle active status")
                    .AddChoices(employees.Select(u => $"{u.Id} - {u.Email} ({(u.IsActive ? "Active" : "Inactive")})"))
            );

            var id = int.Parse(selected.Split('-')[0].Trim());
            _adminService.ChangeStatusUser(id);
            var isActive = _adminService.CheckUserStstus(id);
            var status = isActive ? "Active" : "Inactive";
            SharedUi.Success($"Employee {employees.First(e => e.Id == id).Email} is now {status}");
        }

        private void Delete()
        {
            if (_currentUser == null || _currentUser.Role != Role.Admin)
            {
                AnsiConsole.MarkupLine("[red]Only admin can delete users[/]");
                SharedUi.Pause();
                return;
            }

            var users = _adminService.GetAllUsers().ToList();
            if (!users.Any())
            {
                AnsiConsole.MarkupLine("[red]No users to delete[/]");
                SharedUi.Pause();
                return;
            }

            var selected = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select user to delete")
                    .AddChoices(users.Select(u => $"{u.Id} - {u.Email} ({u.PhoneNumber})"))
            );

            var id = int.Parse(selected.Split('-')[0].Trim());
            var user = _adminService.GetUserById(id);
            if (user == null)
            {
                AnsiConsole.MarkupLine("[red]User not found[/]");
                SharedUi.Pause();
                return;
            }

            if (user.Role == Role.Admin)
            {
                AnsiConsole.MarkupLine("[red]Cannot delete admin user[/]");
                SharedUi.Pause();
                return;
            }

            var confirm = AnsiConsole.Confirm($"Are you sure you want to delete user {user.Email}?");
            if (!confirm) return;

            _adminService.DeleteUser(id);
            SharedUi.Success("User deleted successfully");
        }
    }
}
