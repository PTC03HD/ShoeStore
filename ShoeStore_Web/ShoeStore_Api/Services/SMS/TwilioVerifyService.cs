using Twilio.Rest.Verify.V2.Service;
using Twilio;

namespace ShoeStore_Api.Services.SMS
{
    public class TwilioVerifyService : ITwilioVerifyService
    {
        private readonly string _accountSid;
        private readonly string _authToken;
        private readonly string _serviceSid;

        public TwilioVerifyService(IConfiguration configuration)
        {
            _accountSid = configuration["Twilio:AccountSid"];
            _authToken = configuration["Twilio:AuthToken"];
            _serviceSid = configuration["Twilio:ServiceSid"];

            TwilioClient.Init(_accountSid, _authToken);
        }

        public async Task<string> SendVerificationCode(string phoneNumber)
        {
            var verification = await VerificationResource.CreateAsync(
                to: phoneNumber,
                channel: "sms",
                pathServiceSid: _serviceSid
            );

            return verification.Status; // Returns "pending" if successful
        }

        public async Task<bool> VerifyCode(string phoneNumber, string code)
        {
            var verificationCheck = await VerificationCheckResource.CreateAsync(
                to: phoneNumber,
                code: code,
                pathServiceSid: _serviceSid
            );

            return verificationCheck.Status == "approved";
        }
    }
}
