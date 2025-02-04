namespace ShoeStore_View.Model.Respone.Auth
{
    public class RefreshTokenRespone
    {
        public string accessToken { get; set; }
        public string refreshToken { get; set; }
        public DateTime expiration { get; set; }
    }
}
