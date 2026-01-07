using Model;
using System.Collections.Generic;

namespace BusinessLogic.Interfaces
{
    public interface IProductService
    {
        List<Product> GetAllProducts();
        void AddProduct(Product product,int categoryId);
        bool UpdateProduct(int id, Product updatedProduct);
        bool DeleteProduct(int id);
        IEnumerable<Product> SearchProducts(string query);
        IEnumerable<Product> GetProductsByCategory(int categoryId);
    }
}
