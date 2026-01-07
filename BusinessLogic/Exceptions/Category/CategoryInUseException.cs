using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.Exceptions.Category
{
    public class CategoryInUseException:Exception
    {
        public CategoryInUseException():base("Category cannot be deleted because it has related products") {}
        public CategoryInUseException(string message):base(message){}
    }
}
