using System.ComponentModel.DataAnnotations;

namespace ShoeStore_Api.Models.IActionResult.Auth
{
    public class ForgotPasswordModel
    {
        [EmailAddress]
        [Required(ErrorMessage = "Email is required")]
        public string? Email { get; set; }
    }
}
