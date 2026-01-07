using BusinessLogic.Exceptions;
using BusinessLogic.Exceptions.User;
using BusinessLogic.Interfaces;
using BusinessLogic.Validation;
using DataAccessLayer.Interfaces;
using DataAccessLayer.Utilities;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessLogic.Services
{
    public class UserService : IUserService
    {
        private readonly IGenericRepository<User> _userRepository;
        public UserService(IGenericRepository<User> userRepository)
        {
            _userRepository = userRepository;
        }
        public bool Register(User user)
        {
            var users = _userRepository.GetAll().ToList();
            UserValidator.ValidateUser(user);
            if (users.Any(u => u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
                throw new UserExistsException("Email already exists");
            if (users.Any(u => u.PhoneNumber == user.PhoneNumber))
                throw new UserExistsException("Phone number already exists");
            var isFirstUser = !users.Any();
            user.Role = isFirstUser ? Role.Admin : Role.Employee;
            user.IsActive = isFirstUser;
            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
            _userRepository.Add(user);
            return true;
        }
        public User? Login(Login login)
        {
            if (login == null ||
                string.IsNullOrWhiteSpace(login.UserName) ||
                string.IsNullOrWhiteSpace(login.Password))
                return null;
            var user = _userRepository.GetAll()
                .FirstOrDefault(u =>
                    u.Email.Equals(login.UserName.Trim(), StringComparison.OrdinalIgnoreCase) && u.IsActive);
            if (user == null)
                return null;
            bool isValid = BCrypt.Net.BCrypt.Verify(login.Password.Trim(), user.Password);
            return isValid ? user : null;
        }
        public void InitializeAdmin()
        {
            var users = _userRepository.GetAll();
            if (!users.Any())
            {
                var admin = new User
                {
                    Name="Admin",
                    Email = "admin@gmail.com",
                    PhoneNumber = "0000000000",
                    Password = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    Role = Role.Admin,
                    IsActive = true
                };
                _userRepository.Add(admin);
            }
        }
        public IEnumerable<User> GetAllUsers() => _userRepository.GetAll();

        public IEnumerable<User> SearchUsers(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return _userRepository.GetAll();
            query = query.Trim();
            return _userRepository.GetAll().Where(u =>
                u.Email.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                u.PhoneNumber.Contains(query, StringComparison.OrdinalIgnoreCase));
        }
    }
}
