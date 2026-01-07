using Model;
using System.Collections.Generic;

namespace BusinessLogic.Interfaces
{
    public interface ICategoryService
    {
        List<Category> GetAllCategories();
        void AddCategory(Category category);
        bool DeleteCategory(int id);
        bool UpdateCategory(int id, Category updatedCategory);
        IEnumerable<Category> SearchCategories(string query);
    }
}
