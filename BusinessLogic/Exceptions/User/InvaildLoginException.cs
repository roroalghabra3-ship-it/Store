using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.Exceptions.User
{
    internal class InvaildLoginException:Exception
    {
        public InvaildLoginException()
            : base("Invaild Login !")
        {
        }
        public InvaildLoginException(string message)
            : base(message)
        {
        }
    }
}
