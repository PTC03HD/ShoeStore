using Refit;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.IActionResult.Products;
using ShoeStore_View.Model;

namespace ShoeStore_View.Services.CallApi
{
	public interface IProductItemServices
	{
		[Get("/ProductItem")]
		Task<ApiResponse<ProductPaginationModel>> getAllAsync([Query] FilterProductModel query);
		[Post("/ProductItem/Create")]
		Task<ApiResponse<MessageRespone>> CreateProductItemAsync([Body] FilterProductModel query);
		[Post("/ProductItem/Update")]
		Task<ApiResponse<MessageRespone>> UpdateProductItemAsync([Body] FilterProductModel query);
		[Post("/ProductItem/Delete")]
		Task<ApiResponse<MessageRespone>> DeleteProductItemAsync([Body] FilterProductModel query);
        [Get("/ProductItem/Detail")]
        Task<ApiResponse<ProductDetailRespone>> getProductDetailAsync([Query]string productId);
    }
}
