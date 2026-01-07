using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.Exceptions
{
    public class ValidationException:Exception
    {
        public ValidationException() : base("Validation failed") { }

        public ValidationException(string message) : base(message) { }
    }
}
