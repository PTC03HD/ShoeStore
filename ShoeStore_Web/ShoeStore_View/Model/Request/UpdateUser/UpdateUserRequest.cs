using ShoeStore_Api.Models.IActionResult.Address;

namespace ShoeStore_View.Model.Request.UpdateUser
{
    public class UpdateUserRequest
    {
        public string UserId { get; set; } = null!;
        public string Username { get; set; } = null!;
        public string UserEmail { get; set; } = null!;
        public string? Fullname { get; set; }
        public string? Phonenumber { get; set; }
        public string? Gender { get; set; }
        public DateTime? Dob { get; set; }
        public IFormFile? UserPictureFile { get; set; }
        public string? UserPicture { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsDelete { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }
        public IEnumerable<AddressResponse> AddressList { get; set; }
    }
}
