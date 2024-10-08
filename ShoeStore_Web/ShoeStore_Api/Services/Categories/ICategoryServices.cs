using ShoeStore_Api.Models;
using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Services.Users
{
    public interface ICategoryServices
    {
        public IEnumerable<Category> getCategories();

        public bool CreateCategory(Category category);

        public bool updateCategory(Category category);

        public bool deleteCategory(string categoryId);

        public Category getCategoryById(string categoryId);

        public Category GetCategoryByName(string name);
    }
}
