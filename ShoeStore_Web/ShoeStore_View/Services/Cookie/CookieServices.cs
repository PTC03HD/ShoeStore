
namespace ShoeStore_View.Services.Cookie
{
    public class CookieServices : ICookieServices
    {
        private readonly IHttpContextAccessor httpContextAccessor;
        public CookieServices(IHttpContextAccessor httpContextAccessor)
        {
            this.httpContextAccessor = httpContextAccessor;
        }
        public string GetAccessToken()
        {
            httpContextAccessor.HttpContext.Request.Cookies.TryGetValue("AccessToken", out var token);
            return token;
        }

        public string GetRefreshToken()
        {
            httpContextAccessor.HttpContext.Request.Cookies.TryGetValue("RefreshToken", out var refreshToken);
            return refreshToken;
        }

        public string GetExpirationDate()
        {
            httpContextAccessor.HttpContext.Request.Cookies.TryGetValue("Expiration", out var expirationDate);
            return expirationDate;
        }

        public void RemoveToken()
        {
            httpContextAccessor.HttpContext.Response.Cookies.Delete("AccessToken");
            httpContextAccessor.HttpContext.Response.Cookies.Delete("RefreshToken");
            httpContextAccessor.HttpContext.Response.Cookies.Delete("Expiration");
        }

        public void SetToken(string token, string refreshToken, DateTime expiration)
        {
            var option = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                Expires = DateTime.Now.AddDays(7)
            };
            httpContextAccessor.HttpContext.Response.Cookies.Append("AccessToken", token, option);
            httpContextAccessor.HttpContext.Response.Cookies.Append("RefreshToken", refreshToken, option);
            httpContextAccessor.HttpContext.Response.Cookies.Append("Expiration", expiration.ToString(), option);
        }
         
        public bool IsExpired()
        {
            var expire = GetExpirationDate();
            var check = DateTime.TryParse(expire, out var expireDate);
            check = check ? expireDate.CompareTo(DateTime.UtcNow) <= 0 : false;
            return check;
        }
    }
}
