using Refit;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.IActionResult.Brand;
using ShoeStore_Api.Models.IActionResult.Products;
using ShoeStore_View.Model.Respone.Auth;

namespace ShoeStore_View.Services.CallApi
{
    public interface IBillServices
	{
		[Get("/Bill/All")]
		Task<ApiResponse<List<BillResponse>>> getAllBillsAsync();
        [Get("/Bill/MyBills")]
        Task<ApiResponse<List<BillResponse>>> getMyBillAsync();
        [Get("/Bill/Detail")]
        Task<ApiResponse<BillDetailResponse>> getBillDetailAsync(string billId);


		[Post("/Bill/Create")]
		Task<ApiResponse<MessageRespone>> createBillAsync([Body] CreateBillModel model);
		[Post("/Bill/Payment")]
		Task<ApiResponse<MessageRespone>> paymentAsync([Body] PaymentModel model);
		[Post("/Bill/SetStatus")]
		Task<ApiResponse<MessageRespone>> updateBillAsync([Body] SetStatusModel model);
        [Post("/Bill/Cancel")]
        Task<ApiResponse<MessageRespone>> CancelBillAsync(string billId);

    }
}
