using System.ComponentModel.DataAnnotations;

namespace ShoeStore_Api.Models.IActionResult.Categories
{
    public class ResetPasswordModel
    {
        [Required(ErrorMessage ="Old password is required!")]
        public string? OldPassword { get; set; }



        [Required(ErrorMessage ="New password is required!")]
        public string? NewPassword { get; set; }



        [Required(ErrorMessage ="Confirm password is required!")]

        public string? ConfirmPassword { get; set; }
    }
}
