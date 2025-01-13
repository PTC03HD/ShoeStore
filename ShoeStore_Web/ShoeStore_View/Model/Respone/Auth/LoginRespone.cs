namespace ShoeStore_View.Model.Respone.Auth
{
    public class LoginRespone
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public DateTime Expiration { get; set; }
    }
}
