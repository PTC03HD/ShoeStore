using System.ComponentModel.DataAnnotations;

namespace ShoeStore_Api.Models.IActionResult.User
{
    public class CreateUserModel
    {
        [Required(ErrorMessage = "Username is required")]
        public string? Username { get; set; }

        [EmailAddress]
        [Required(ErrorMessage = "Email is required")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string? Password { get; set; }
        public string? Picture { get; set; }
    }
}
