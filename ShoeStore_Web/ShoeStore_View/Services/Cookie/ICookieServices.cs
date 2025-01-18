namespace ShoeStore_View.Services.Cookie
{
    public interface ICookieServices
    {
        void SetToken(string token, string refreshToken, DateTime expiration);
        void RemoveToken();
        string GetAccessToken();
        string GetRefreshToken();
        string GetExpirationDate();
        bool IsExpired();
    }
}
