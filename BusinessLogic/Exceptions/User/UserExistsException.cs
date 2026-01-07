using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.Exceptions.User
{
    public class UserExistsException : Exception
    {
        public UserExistsException()
            : base("Username already exists!")
        {
        }
        public UserExistsException(string message)
            : base(message)
        {
        }
    }
}
