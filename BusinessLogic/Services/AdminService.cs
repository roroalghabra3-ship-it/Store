using BusinessLogic.Exceptions;
using BusinessLogic.Exceptions.User;
using BusinessLogic.Validation;
using DataAccessLayer.Interfaces;
using Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.Services
{
    public sealed class AdminService
    {
        private readonly IGenericRepository<User> _userRepository;
        public AdminService(IGenericRepository<User> userRepository)=> _userRepository = userRepository;
        public IEnumerable<User> GetAllUsers() => _userRepository.GetAll();
        public User GetUserById(int id)
        {
            return _userRepository.GetById(id);
        }
        public void UpdateUser(User updatedUser)
        {
            var users = _userRepository.GetAll().ToList();

            var existing = users.FirstOrDefault(u => u.Id == updatedUser.Id);
            if (existing == null)
                throw new Exception("User not found!");
            if (users.Any(u => u.Id != updatedUser.Id &&
                               u.Email.Equals(updatedUser.Email, StringComparison.OrdinalIgnoreCase)))
            {
                throw new Exception("This email is already used by another user!");
            }

            UserValidator.ValidateUser(updatedUser);

            existing.Name = updatedUser.Name; 
            existing.Email = updatedUser.Email;
            existing.PhoneNumber = updatedUser.PhoneNumber;
            existing.Password = updatedUser.Password; 
            _userRepository.Update(existing);
        }
        public void DeleteUser(int id)
        {
            var users = _userRepository.GetAll().ToList();
            var user = users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                throw new Exception("User not found!");
            if (user.Role == Role.Admin)
                throw new Exception("you cant't delete admin account");
            _userRepository.Delete(id);
        }
        public bool ChangeStatusUser(int userId)
        {
            var user = _userRepository.GetById(userId);
            if (user == null) throw new UserExistsException("User Not Found");
            user.IsActive = (!user.IsActive) ? true : false;
            _userRepository.Update(user);
            return true;
        }
        public bool CheckUserStstus(int userId)
        {
            var user = _userRepository.GetById(userId);
            return user.IsActive;
        }
    }
}
