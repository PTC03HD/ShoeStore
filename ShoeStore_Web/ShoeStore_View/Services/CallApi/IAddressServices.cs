using Refit;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.IActionResult.Brand;
using ShoeStore_Api.Models.IActionResult.Products;
using ShoeStore_View.Model;

namespace ShoeStore_View.Services.CallApi
{
	public interface IAddressServices
	{
		[Get("/Addresses/User/All")]
		Task<ApiResponse<List<AddressResponse>>> getAllMyAddressAsync();

		[Post("/Addresses/Create")]
		Task<ApiResponse<MessageRespone>> createAddressAsync([Body] CreateAddressModel model);
		[Post("/Addresses/Update")]
		Task<ApiResponse<MessageRespone>> updateAddressAsync([Body] UpdateAddressModel model);
		[Post("/Addresses/SetDefault")]
		Task<ApiResponse<MessageRespone>> setDefaultAddressAsync([Body] SetAddressDefaultModel model);
        [Post("/Addresses/Delete")]
        Task<ApiResponse<MessageRespone>> deleteAddressAsync(string billId);
    }
}
