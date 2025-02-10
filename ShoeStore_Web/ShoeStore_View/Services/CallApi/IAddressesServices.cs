using Refit;
using ShoeStore_Api.Models.IActionResult.Address;
using ShoeStore_View.Model.Respone.Auth;

namespace ShoeStore_View.Services.CallApi
{
    public interface IAddressesServices
    {
        [Post("/Addresses/Create")]
        Task<ApiResponse<MessageRespone>> CreateAddressAsync([Body] CreateAddressModel model);
        [Post("/Addresses/Update")]
        Task<ApiResponse<MessageRespone>> UpdateAddressAsync([Body] UpdateAddressModel model);
        [Post("/Addresses/Delete")]
        [Headers("Content-Type: application/json")]
        Task<ApiResponse<MessageRespone>> DeleteAddressAsync([Body] string addressId);
        [Get("/Addresses/All")]
        Task<ApiResponse<List<AddressResponse>>> GetAllAsync();
        [Get("/Addresses/User/All")]
        Task<ApiResponse<List<AddressResponse>>> GetAllByUserIdAsync();
        [Post("/Addresses/SetDefault")]
        Task<ApiResponse<MessageRespone>> SetDefaultAsync([Body] SetAddressDefaultModel model);
    }
}
