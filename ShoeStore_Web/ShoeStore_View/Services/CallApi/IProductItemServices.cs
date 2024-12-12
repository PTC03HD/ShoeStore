using Microsoft.AspNetCore.Mvc;
using Refit;
using ShoeStore_Api.Models.IActionResult.ProductItems;
using ShoeStore_Api.Models.Tables;
using ShoeStore_View.Model.Respone.Auth;

namespace ShoeStore_View.Services.CallApi
{
    public interface IProductItemServices
    {
        [Get("/ProductItem")]
        public Task<ApiResponse<IList<ProductItemRespone>>> getProductItemAsync([Query] string? productId);
        [Post("/ProductItem/Create")]
        public Task<ApiResponse<MessageRespone>> createProductItemAsync([Body] InputProductItemModel inputProductItemCreate);
        [Post("/ProductItem/Update")]
        public Task<ApiResponse<MessageRespone>> updateProductItemAsync([Body] InputProductItemModel inputProductItemCreate);
        [Post("/ProductItem/Delete")]
        public Task<ApiResponse<MessageRespone>> deleteProductItemAsync([Body] string productItemId);
    }
}
