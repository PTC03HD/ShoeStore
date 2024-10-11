using System.Security.Claims;

namespace ShoeStore_Api.Services.Mail
{
    public interface IMailServices
    {
        public bool isValidEmail(string email);
        public void SendEmail(string email, string subject, string message);
        public string GenerateToken(string userId);
        public ClaimsPrincipal ValidateToken(string token);
    }
}
