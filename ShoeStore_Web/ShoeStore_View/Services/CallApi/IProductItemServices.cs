using Refit;
using ShoeStore_Api.Models.IActionResult.ProductItems;
using ShoeStore_Api.Models.IActionResult.Products;
using ShoeStore_View.Model.Respone.Auth;

namespace ShoeStore_View.Services.CallApi
{
    public interface IProductItemServices
    {
        [Get("/ProductItem")]
        public Task<ApiResponse<ProductItemPaginationModel>> getProductItemAsync(FilterProductItemModel query);
        [Post("/ProductItem/Create")]
        public Task<ApiResponse<MessageRespone>> createProductItemAsync([Body] InputProductItemModel inputProductItemCreate);
        [Post("/ProductItem/Update")]
        public Task<ApiResponse<MessageRespone>> updateProductItemAsync([Body] UpdateProductItemModel updateProductItem);
        [Post("/ProductItem/Delete")]
        public Task<ApiResponse<MessageRespone>> deleteProductItemAsync([Body] string productItemId);
        [Get("/ProductItem/Detail")]
        Task<ApiResponse<ProductDetailRespone>> getProductDetailAsync([Query] string productId);
    }
}
