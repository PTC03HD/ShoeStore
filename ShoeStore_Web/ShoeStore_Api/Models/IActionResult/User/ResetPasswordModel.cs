namespace ShoeStore_Api.Models.IActionResult.Categories
{
    public class ResetPasswordModel
    {
        public string? Id { get; set; }
        public string? OldPassword { get; set; }
        public string? NewPassword { get; set; }
        public string? ConfirmPassword { get; set; }
    }
}
