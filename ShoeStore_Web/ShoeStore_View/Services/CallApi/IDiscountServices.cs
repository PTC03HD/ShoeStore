using Refit;
using ShoeStore_Api.Models.IActionResult.Discount;
using ShoeStore_Api.Models.IActionResult.ProductDiscount;
using ShoeStore_View.Model.Respone.Auth;

namespace ShoeStore_View.Services.CallApi
{
    public interface IDiscountServices
    {
        [Get("/Discount/All")]
        Task<ApiResponse<List<DiscountResponse>>> getAllAsync();
        [Post("/Discount/Create")]
        Task<ApiResponse<MessageRespone>> CreateDiscountAsync([Body] CreateDiscountModel model);
        [Post("/Discount/Update")]
        Task<ApiResponse<MessageRespone>> UpdateDiscountAsync([Body] UpdateDiscountModel model);
        [Post("/Discount/Delete")]
        Task<ApiResponse<MessageRespone>> DeleteDiscountAsync(string DiscountId);
        [Post("/Discount/AddProDis")]
        Task<ApiResponse<MessageRespone>> AddProductDiscountAsync([Body] AddProductDiscountModel model);
        [Post("/Discount/RemoveProDis")]
        Task<ApiResponse<MessageRespone>> RemoveProductDiscountAsync([Body] DeleteProDiscountModel model);

    }
}
