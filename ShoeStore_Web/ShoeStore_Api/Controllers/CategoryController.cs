using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models;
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
        public IActionResult createCategory(CreateCategoryModel model)
        {
            var categoryExist = _categoryManger.GetCategoryByName(model.Name);
            if (categoryExist != null)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Category already exists!" });

            Category category = new Category()
            {
                CategoryId = Guid.NewGuid().ToString(),
                CategoryName = model.Name,
            };
            //tao user moi
            var result = _categoryManger.CreateCategory(category);
            if (!result)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Category creation failed! Please check Category details and try again." });

            return Ok(new Response { Status = "Success", Message = "Category created successfully!" });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Route("Update")]
        public IActionResult updateCategory(UpdateCategoryModel model)
        {
            var categoryExist = _categoryManger.getCategoryById(model.Id);
            if (categoryExist == null)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Category doesn't existed!" });
            categoryExist.CategoryName = model.Name;
            var result = _categoryManger.updateCategory(categoryExist);
            if (!result)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Category update failed! Please check Cateogry details and try again." });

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
            var result = _categoryManger.deleteCategory(categoryId);
            if (!result)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Category delete failed! Please check category details and try again." });

            return Ok(new Response { Status = "Success", Message = "Category deleted successfully!" });
        }
    }
}
