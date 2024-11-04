using Refit;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.IActionResult.Products;
using ShoeStore_View.Model;

namespace ShoeStore_View.Services.CallApi
{
	public interface IProductServices
	{
		[Get("/Product")]
		Task<ApiResponse<List<ProductRespone>>> getAllAsync([Query] FilterProductModel query);
		[Post("/Product/Create")]
		Task<ApiResponse<ProductRespone>> CreateProductAsync([Body] FilterProductModel query);
		[Post("/Product/Update")]
		Task<ApiResponse<ProductRespone>> UpdateProductAsync([Body] FilterProductModel query);
		[Post("/Product/Delete")]
		Task<ApiResponse<ProductRespone>> DeleteProductAsync([Body] FilterProductModel query);
	}
}
