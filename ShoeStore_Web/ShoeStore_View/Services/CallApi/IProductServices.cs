using Refit;
using ShoeStore_Api.Models.Entity.Products;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.IActionResult.Products;
using ShoeStore_View.Model.Respone.Auth;

namespace ShoeStore_View.Services.CallApi
{
    public interface IProductServices
	{
		[Get("/Product")]
		Task<ApiResponse<ProductPaginationModel>> getAllAsync([Query] FilterProductModel query);
		[Post("/Product/Create")]	
		Task<ApiResponse<MessageRespone>> CreateProductAsync([Body] InputProductModel inputProduct);
		[Post("/Product/Create/ProductVariants")]	
		Task<ApiResponse<MessageRespone>> CreateProductWithVariantsAsync([Body] ProductVariantEntity inputProduct);
		[Post("/Product/Update")]
		Task<ApiResponse<MessageRespone>> UpdateProductAsync([Body] InputProductModel updateProduct);
		[Post("/Product/Delete")]
        [Headers("Content-Type: application/json")]
        Task<ApiResponse<MessageRespone>> DeleteProductAsync([Body] string productId);
	}
}
