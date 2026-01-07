using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.Exceptions
{
    public class NoDataFoundException : Exception
    {
        public NoDataFoundException() : base("No data found.") { }
        public NoDataFoundException(string message):base(message){}
        public NoDataFoundException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
