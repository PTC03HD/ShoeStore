namespace ShoeStore_Api.Services.SMS
{
    public interface ITwilioVerifyService
    {
        public Task<string> SendVerificationCode(string phoneNumber);
        public Task<bool> VerifyCode(string phoneNumber, string code);
    }
}
