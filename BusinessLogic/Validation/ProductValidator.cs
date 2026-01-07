using BusinessLogic.Exceptions;
using Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.Validation
{
    public static class ProductValidator
    {
        public static void ValidateProdcut(Product product)
        {
            if (product.Quantity <= 0 ||product.Price<=0)
                throw new ValidationException("Product price and quantity must be greater than zero");
        }
    }
}
