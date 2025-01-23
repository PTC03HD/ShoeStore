using Refit;
using ShoeStore_Api.Models.IActionResult.User;
using ShoeStore_View.Model.Respone.Auth;

namespace ShoeStore_View.Services.CallApi
{
    public interface IUserServices
    {
        [Get("/User/All")]
        Task<ApiResponse<List<UserResponse>>> GetAllAsync();
        [Get("/User/Information")]
        Task<ApiResponse<UserResponse>> GetInforAsync();
        [Post("/User/UpdatePassword")]
        Task<ApiResponse<MessageRespone>> UpdateUserPasswordAsync([Body] UpdatePasswordModel updatePassword);
        [Post("/User/UpdateUser")]
        Task<ApiResponse<MessageRespone>> UpdateUserAsync([Body] UpdateUserModel model);
        [Post("/User/Delete")]
        Task<ApiResponse<MessageRespone>> DeleteUserAsync(string userId);
        [Post("/User/Unban")]
        Task<ApiResponse<MessageRespone>> UnbanUserAsync(string userId);
        [Post("/User/ResetPassword")]
        Task<ApiResponse<MessageRespone>> ResetPasswordAsync([Body] ResetPasswordModel model);
        [Post("/User/Create")]
        Task<ApiResponse<MessageRespone>> CreateUserAsync([Body] CreateUserModel model);

    }
}
