namespace ShoeStore_Api.Models.IActionResult.Auth
{
    public interface VerifyRequest
    {
        public string PhoneNumber { get; set; }
        public string Code { get; set; }
    }
}
