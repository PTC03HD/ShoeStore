using Refit;
using ShoeStore_Api.Models.IActionResult;
using ShoeStore_Api.Models.IActionResult.Categories;
using ShoeStore_View.Model.Respone.Auth;

namespace ShoeStore_View.Services.CallApi
{
    public interface ICategoryServices
	{
		[Get("/Category")]
		Task<ApiResponse<List<CategoryResponse>>> getAllAsync();
		[Post("/Category/Create")]
		Task<ApiResponse<MessageRespone>> CreateCategoryAsync([Body] CreateCategoryModel model);
		[Post("/Category/Update")]
		Task<ApiResponse<MessageRespone>> UpdateCategoryAsync([Body] UpdateCategoryModel model);
		[Post("/Category/Delete")]
		Task<ApiResponse<MessageRespone>> DeleteCategoryAsync(string CategoryId);
	}
}
