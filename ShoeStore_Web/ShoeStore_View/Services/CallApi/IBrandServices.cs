using Refit;
using ShoeStore_Api.Models.IActionResult.Brand;
using ShoeStore_Api.Models.IActionResult.Products;
using ShoeStore_View.Model.Respone.Auth;

namespace ShoeStore_View.Services.CallApi
{
    public interface IBrandServices
	{
		[Get("/Brand")]
		Task<ApiResponse<List<BrandResponse>>> getAllAsync();
		[Post("/Brand/Create")]
		Task<ApiResponse<MessageRespone>> CreateBrandAsync([Body] CreateBrandModel model);
		[Post("/Brand/Update")]
		Task<ApiResponse<MessageRespone>> UpdateBrandAsync([Body] UpdateBrandModel model);
		[Post("/Brand/Delete")]
		Task<ApiResponse<MessageRespone>> DeleteBrandAsync(string brandId);
	}
}
