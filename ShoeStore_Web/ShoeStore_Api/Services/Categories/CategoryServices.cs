using GenericRepository.GenericRepository;
using Microsoft.IdentityModel.Tokens;
using ShoeStore_Api.Models;
using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Services.Users
{
    public class CategoryServices : ICategoryServices
    {
        private readonly IGenericRepository<Category, string> categoryRepo;
        public CategoryServices(IGenericRepository<Category, string> categoryRepo)
        {
            this.categoryRepo = categoryRepo;
        }

        public bool CreateCategory(Category category)
        {
            if (category.CategoryName ==null)
            {
                throw new ArgumentNullException("Category is null");
            }
            int result = categoryRepo.Insert(category);
            categoryRepo.SaveChanges();
            return result > 0;
        }

        public bool deleteCategory(string categoryId)
        {
            if (categoryId == null)
            {
                throw new ArgumentNullException("CategoryId is null");
            }
            var category = categoryRepo.SelectWithKey(categoryId);
            category.IsDelete = true;
            int result = this.categoryRepo.Update(category);
            if(category.ParentId == null)
            {
                var categories = getCategories().Where(x=>x.ParentId == categoryId);
                if(!categories.IsNullOrEmpty())
                {
                    foreach (var c in categories)
                    {
                        c.ParentId = null;
                        result = this.categoryRepo.Update(category);
                    }
                }
            }
            categoryRepo.SaveChanges();
            return result > 0;
        }

        public IEnumerable<Category> getCategories()
        {
            return categoryRepo.Select().Where(x=>x.IsDelete==false).ToList();
        }

        public Category getCategoryById(string categoryId)
        {
            if (categoryId == null)
            {
                throw new ArgumentNullException("CategoryId is null");
            }
            return categoryRepo.SelectWithKey(categoryId);
        }

        public Category GetCategoryByName(string name)
        {
            if (name == null)
            {
                throw new ArgumentNullException("categoryName is null");
            }
            return categoryRepo.Select().Where(x => x.CategoryName.ToLower().Trim() == name.ToLower().Trim() && x.IsDelete == false).FirstOrDefault();
        }

        public bool updateCategory(Category category)
        {
            if (category.CategoryName == null || category.CategoryId == null)
            {
                throw new ArgumentNullException("Category is null");
            }
            int result = categoryRepo.Update(category);
            categoryRepo.SaveChanges();
            return result > 0;
        }
    }
}
