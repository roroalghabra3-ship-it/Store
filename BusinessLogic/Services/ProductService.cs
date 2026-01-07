using BusinessLogic.Exceptions;
using BusinessLogic.Validation;
using DataAccessLayer.Interfaces;
using Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using BusinessLogic.Interfaces;

namespace BusinessLogic.Services
{
    public class ProductService : IProductService
    {
        private readonly IGenericRepository<Product> _productRepo;
        private readonly IGenericRepository<Category> _categoryRepo;
        public ProductService(IGenericRepository<Product> productRepo, IGenericRepository<Category> categoryRepo)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
        }
        public List<Product> GetAllProducts()
        {
            return _productRepo.GetAll().ToList();
        }
        public void AddProduct(Product product,int CategoryId)
        {
            var category = _categoryRepo.GetAll()
                    .FirstOrDefault(c => c.Id == CategoryId);
            if (category == null)
                throw new NoDataFoundException("Category not found");
            if (CategoryId > 0)
                product.CategoryId = CategoryId;

            if (product.Price < 0) throw new ArgumentException("Price must be non-negative");
            if (product.Quantity < 0) throw new ArgumentException("Quantity must be non-negative");

            product.CreatedAt = DateTime.Now;
            product.UpdatedAt = DateTime.Now;
            ProductValidator.ValidateProdcut(product);
            _productRepo.Add(product);
        }
        public bool UpdateProduct(int id, Product updatedProduct)
        {
            var existingProduct = _productRepo.GetById(id);
            if (existingProduct != null)
            {
                existingProduct.Name = updatedProduct.Name;
                existingProduct.Quantity = updatedProduct.Quantity;
                existingProduct.Price = updatedProduct.Price;
                existingProduct.UpdatedAt = DateTime.Now;
                _productRepo.Update(existingProduct);
                return true;
            }
            return false;
        }
        public bool DeleteProduct(int id)
        {
            var product = _productRepo.GetById(id);
            if (product != null)
            {
                _productRepo.Delete(id);
                return true;
            }
            return false;
        }
        public IEnumerable<Product> SearchProducts(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return GetAllProducts();
            query = query.Trim();
            return _productRepo.GetAll().Where(p => p.Name.Contains(query, StringComparison.OrdinalIgnoreCase));
        }
        public IEnumerable<Product> GetProductsByCategory(int categoryId)
        {
            return _productRepo.GetAll().Where(p => p.CategoryId == categoryId);
        }
    }
}
