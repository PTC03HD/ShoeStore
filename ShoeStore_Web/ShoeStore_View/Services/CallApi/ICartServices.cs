using Refit;
using ShoeStore_Api.Models.IActionResult.Brand;
using ShoeStore_Api.Models.IActionResult.CartItem;
using ShoeStore_View.Model.Respone.Auth;

namespace ShoeStore_View.Services.CallApi
{
    public interface ICartServices
    {
        [Get("/Cart/GetMyCart")]
        Task<ApiResponse<CartResponse>> getMyCartAsync();

        [Post("/Cart/AddToCart")]
        Task<ApiResponse<MessageRespone>> addtoCartAsync([Body] AddToCartModel model);
        [Post("/Cart/UpdateCartItem")]
        Task<ApiResponse<MessageRespone>> updateCartAsync([Body] UpdateCartItemModel model);
        [Post("/Cart/DeleteCartItem")]
        Task<ApiResponse<MessageRespone>> deleteCartAsync(string cartItemId);
        [Post("/Cart/ApplyDiscount")]
        Task<ApiResponse<MessageRespone>> ApplyDiscountAsync([Body] UpdateCartModel model);
    }
}
