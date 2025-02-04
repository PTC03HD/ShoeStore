namespace ShoeStore_Api.Models.IActionResult.User
{
    public class UpdatePasswordModel
    {
        public string oldPassword { get; set; }
        public string newPassword { get; set; }
        public string confirmPassword { get; set; }
    }
}
