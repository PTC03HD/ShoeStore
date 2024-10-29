using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.Tables;
using ShoeStore_Api.Models.IActionResult.Categories;
using ShoeStore_Api.Services.Users;

namespace ShoeStore_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryServices _categoryManger;
        public CategoryController(ICategoryServices categoryServices)
        {
            _categoryManger = categoryServices;
        }

        [HttpGet]
        [Route("All")]
        public IActionResult getAll()
        {
            try
            {
                var categories = _categoryManger.getCategories();
                List<CategoryResponse> categoriesView = new List<CategoryResponse>();
                foreach (var item in categories)
                {
                    categoriesView.Add(new CategoryResponse
                    {
                        Id = item.CategoryId,
                        Name = item.CategoryName
                    });
                }
                return Ok(categoriesView);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [Authorize(Roles ="Admin")]
        [HttpPost]
        [Route("Create")]
        public IActionResult createCategory([FromBody] CreateCategoryModel model)
        {
            var categoryExist = _categoryManger.GetCategoryByName(model.Name);
            if (categoryExist != null)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Category already exists!" });
            Category category;
            if(model.ParentId != null)
            {
                category = new Category()
                {
                    CategoryId = Guid.NewGuid().ToString(),
                    CategoryName = model.Name,
                    ParentId = model.ParentId
                };
            }
            else
            {
                category = new Category()
                {
                    CategoryId = Guid.NewGuid().ToString(),
                    CategoryName = model.Name,
                };
            }
            try
            {
                var result = _categoryManger.CreateCategory(category);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Category creation failed! Please check Category details and try again." });
            }

            return Ok(new Response { Status = "Success", Message = "Category created successfully!" });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Route("Update")]
        public IActionResult updateCategory([FromBody]UpdateCategoryModel model)
        {
            var categoryExist = _categoryManger.getCategoryById(model.Id);
            if (categoryExist == null)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Category doesn't existed!" });
            categoryExist.CategoryName = model.Name;
            categoryExist.ParentId = model.ParentId;
            try
            {
                var result = _categoryManger.updateCategory(categoryExist);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Category update failed! Please check Cateogry details and try again." });
            }

            return Ok(new Response { Status = "Success", Message = "Category updated successfully!" });

        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Route("Delete")]
        public IActionResult deleteCateogry(string categoryId)
        {
            var categoryExist = _categoryManger.getCategoryById(categoryId);
            if (categoryExist == null)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Category doesn't existed!" });
            try
            {
                var cateList = _categoryManger.getCategories().Where(c => c.ParentId == categoryId);
                foreach (var cate in cateList)
                {
                    cate.ParentId = null;
                    _categoryManger.updateCategory(cate);
                }
                _categoryManger.deleteCategory(categoryId);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Category delete failed! Please check category details and try again." });
            }

            return Ok(new Response { Status = "Success", Message = "Category deleted successfully!" });
        }
    }
}
