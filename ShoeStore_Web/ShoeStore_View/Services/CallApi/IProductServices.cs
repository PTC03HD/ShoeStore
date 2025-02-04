using Refit;
using ShoeStore_Api.Models.Entity.Products;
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
		[Post("/Product/Create/ProductVariants")]	
		Task<ApiResponse<MessageRespone>> CreateProductWithVariantsAsync([Body] ProductVariantEntity query);
		[Post("/Product/Update")]
		Task<ApiResponse<MessageRespone>> UpdateProductAsync([Body] FilterProductModel query);
        [Headers("Content-Type: application/json")]
        Task<ApiResponse<MessageRespone>> DeleteProductAsync([Body] string productId);																								
    }

}
