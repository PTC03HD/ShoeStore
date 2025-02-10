using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_View.Services.CallApi;
using ShoeStore_View.Services.Cookie;

namespace ShoeStore_View.Handlers
{
    public class AuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IAuthenticateServices _authenticateServices;
        private readonly ICookieServices _cookieServices;

        public AuthenticationMiddleware(RequestDelegate next, IAuthenticateServices authenticateServices, ICookieServices cookieServices)
        {
            _next = next;
            _authenticateServices = authenticateServices;
            _cookieServices = cookieServices;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Console.WriteLine($"Middleware called for path: {context.Request.Path}, method: {context.Request.Method}");
            var accessToken = _cookieServices.GetAccessToken();
            if (!string.IsNullOrEmpty(accessToken))
            {
                var expire = _cookieServices.GetExpirationDate();
                var check = DateTime.TryParse(expire, out var expireDate);
                check = check ? expireDate.CompareTo(DateTime.UtcNow) <= 0 : false;

                var refreshToken = _cookieServices.GetRefreshToken();
                if (!string.IsNullOrEmpty(refreshToken) && check)
                {
                    var newToken = await _authenticateServices.RefreshTokenAsync(new TokenModel
                    {
                        AccessToken = accessToken,
                        RefreshToken = refreshToken
                    });
                    if (newToken != null && !string.IsNullOrEmpty(newToken?.Content?.accessToken) && !string.IsNullOrEmpty(newToken?.Content?.refreshToken))
                    {
                        _cookieServices.SetToken(newToken.Content.accessToken, newToken.Content.refreshToken, newToken.Content.expiration);
                    }
                }
            }
            await _next(context);
        }
    }
}
