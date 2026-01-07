using DataAccessLayer.Interfaces;
using Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using DataAccessLayer.Utilities;
using BusinessLogic.Exceptions.Category;
using System.Linq;
using BusinessLogic.Interfaces;

namespace BusinessLogic.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IGenericRepository<Category> _categoryRepository;
        private readonly IGenericRepository<Product> _productRepo;
        public CategoryService(IGenericRepository<Category> categoryRepo, IGenericRepository<Product> productRepo)
        {
            _categoryRepository = categoryRepo;
            _productRepo = productRepo;
        }
        public List<Category> GetAllCategories()
        {
            return _categoryRepository.GetAll().ToList();
        }

        public void AddCategory(Category category)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category));

            var categories = _categoryRepository.GetAll();
            var oldCategory = categories.FirstOrDefault(c => string.Equals(c.Name, category.Name, StringComparison.OrdinalIgnoreCase));
            if (oldCategory != null)
                throw new CategoryInUseException();
            _categoryRepository.Add(category);
        }
        public bool DeleteCategory(int id)
        {
            var category = _categoryRepository.GetById(id);
            if (category == null) return false;

            var hasProducts = _productRepo.GetAll().Any(p => p.CategoryId == category.Id);
            if (hasProducts)
                throw new CategoryInUseException("The item cannot be deleted because there are related products");

            _categoryRepository.Delete(id);
            return true;
        }
        public bool UpdateCategory(int id, Category updatedCategory)
        {
            var existingCategory = _categoryRepository.GetById(id);
            if (existingCategory != null)
            {
                existingCategory.Name = updatedCategory.Name;
                _categoryRepository.Update(existingCategory);
                return true;
            }
            return false;
        }

        public IEnumerable<Category> SearchCategories(string query)         
        {
            if (string.IsNullOrWhiteSpace(query)) return GetAllCategories();
            query = query.Trim();
            return _categoryRepository.GetAll().Where(c => c.Name.Contains(query, StringComparison.OrdinalIgnoreCase));
        }
    }
}
