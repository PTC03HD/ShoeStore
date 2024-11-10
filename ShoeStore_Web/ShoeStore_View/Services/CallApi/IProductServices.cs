using Refit;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.IActionResult.Products;
using ShoeStore_View.Model;

namespace ShoeStore_View.Services.CallApi
{
	public interface IProductServices
	{
		[Get("/Product")]
		Task<ApiResponse<ProductPaginationModel>> getAllAsync([Query] FilterProductModel query);
		[Post("/Product/Create")]
		Task<ApiResponse<MessageRespone>> CreateProductAsync([Body] FilterProductModel query);
		[Post("/Product/Update")]
		Task<ApiResponse<MessageRespone>> UpdateProductAsync([Body] FilterProductModel query);
		[Post("/Product/Delete")]
		Task<ApiResponse<MessageRespone>> DeleteProductAsync([Body] FilterProductModel query);
        [Get("/Product/Detail")]
        Task<ApiResponse<ProductRespone>> ProductDetailAsync([Body] FilterProductModel query);
    }
}
