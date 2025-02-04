using Refit;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_View.Model.Respone.Auth;

namespace ShoeStore_View.Services.CallApi
{
    public interface IAuthenticateServices
    {
        [Post("/Authenticate/Login")]
        Task<ApiResponse<LoginRespone>> LoginAsync([Body] LoginModel loginUser);
        [Post("/Authenticate/Logout")]
        Task<ApiResponse<MessageRespone>> LogoutAsync();
        [Post("/Authenticate/Register")]
        Task<ApiResponse<MessageRespone>> RegisterAsync([Body] RegisterModel registerUser);
        [Post("/Authenticate/ForgotPassword")]
        Task<ApiResponse<MessageRespone>> ForgotPasswordAsync([Body] ForgotPasswordModel forgotPassUser);
        [Post("/Authenticate/refresh-token")]
        Task<ApiResponse<RefreshTokenRespone>> RefreshTokenAsync([Body] TokenModel token);
        [Post("/Authenticate/revoke-alls")]
        Task<ApiResponse<MessageRespone>> RevokeAllAsync();

    }
}
