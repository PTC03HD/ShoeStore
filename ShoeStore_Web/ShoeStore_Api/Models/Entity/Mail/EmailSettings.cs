namespace ShoeStore_Api.Models.Entity.Mail
{
    public class EmailSettings
    {
        public string Host { get; set; }
        public int Port { get; set; }
        public string EmailFrom { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public bool EnableSsl { get; set; }
    }
}
