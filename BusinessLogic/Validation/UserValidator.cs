using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.RegularExpressions;

namespace BusinessLogic.Validation
{
    public static class UserValidator
    {

        private static readonly Regex _emailRegex =
            new Regex(@"^[\w\.-]+@([\w\-]+\.)+[A-Za-z]{2,}$");

        private static readonly Regex _passwordRegex =
            new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@#$%^&*!]).{8,}$");
        public static void ValidateUser(Model.User user)
        {
            if (user == null)
                throw new ValidationException("User cannot be null");

            ValidateName(user.Name);
            ValidateEmail(user.Email);
            ValidatePhone(user.PhoneNumber);
            ValidatePassword(user.Password);
        }
        public static void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ValidationException("Name is required");

            if (name.Length < 3 || name.Length > 20)
                throw new ValidationException("Name must be between 3 and 20 characters");

            if (!Regex.IsMatch(name, @"^[a-zA-Z0-9_-]+$"))
                throw new ValidationException("Name can contain only letters, numbers, _ and -");
        }
        public static void ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ValidationException("Email is required");

            if (!_emailRegex.IsMatch(email.Trim()))
                throw new ValidationException("Invalid email format");
        }
        public static void ValidatePhone(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                throw new ValidationException("Phone number is required");

            phoneNumber = phoneNumber.Trim();

            if (!phoneNumber.StartsWith("09") || phoneNumber.Length != 10 || !phoneNumber.All(char.IsDigit))
                throw new ValidationException("Phone number must start with 09 and have 10 digits");

            if (phoneNumber.Distinct().Count() == 1 || IsSequential(phoneNumber) || HasRepeatedPattern(phoneNumber)||repetitive(phoneNumber))
                throw new ValidationException("Phone number is invalid or repetitive/sequential");
        }
        public static void ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ValidationException("Password is required");

            if (!_passwordRegex.IsMatch(password))
                throw new ValidationException("Password must be at least 8 characters and include upper-case, lower-case, number, and special character");
        }

        public static void ValidatePasswordConfirmation(string password, string confirmPassword)
        {
            if (!string.Equals(password, confirmPassword))
                throw new ValidationException("Password and confirmation do not match");
        }
        private static bool IsSequential(string s)
        {
            bool asc = true, desc = true;
            for (int i = 1; i < s.Length; i++)
            {
                int prev = s[i - 1] - '0';
                int cur = s[i] - '0';
                if (cur != prev + 1) asc = false;
                if (cur != prev - 1) desc = false;
            }
            return asc || desc;
        }
        private static bool HasRepeatedPattern(string s)
        {
            int n = s.Length;
            for (int p = 1; p <= n / 2; p++)
            {
                if (n % p != 0) continue;
                string part = s.Substring(0, p);
                string built = string.Concat(Enumerable.Repeat(part, n / p));
                if (built == s) return true;
            }
            return false;
        }
         private static bool repetitive(string s)
        {
            var core = s.Substring(2);

            if (core.Distinct().Count() == 1)
                return true;
            return false;
        }
    }
}
