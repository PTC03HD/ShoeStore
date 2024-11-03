namespace ShoeStore_View.Model
{
    public class RefreshTokenRespone
    {
        public string accessToken { get; set; }
        public string refreshToken { get; set; }
        public DateTime expiration { get; set; }
    }
}
