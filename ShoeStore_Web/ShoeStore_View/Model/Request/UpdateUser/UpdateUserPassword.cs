using System.ComponentModel.DataAnnotations;

namespace ShoeStore_View.Model.Request.UpdateUser
{
    public class UpdateUserPassword
    {
        [Required(ErrorMessage = "Current passwords is required.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Password must be at least 6 characters.")]
        [DataType(DataType.Password)]
        public string oldPassword { get; set; }
        [Required(ErrorMessage = "New passwords is required.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
        [DataType(DataType.Password)]
        public string newPassword { get; set; }
        [Required(ErrorMessage = "Confirm passwords is required.")]
        [DataType(DataType.Password)]
        [Compare("newPassword", ErrorMessage = "Passwords do not match.")]
        public string confirmPassword { get; set; }
    }
}
