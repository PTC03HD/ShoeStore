using ShoeStore_Api.Models.IActionResult.Brand;

namespace ShoeStore_Api.Models.IActionResult.User
{
    public class UserResponse
    {
        public string UserId { get; set; } = null!;
        public string Username { get; set; } = null!;
        public string UserEmail { get; set; } = null!;
        public string? UserPicture { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsDelete { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }
        public IEnumerable<AddressResponse> AddressList { get; set; }
    }
}
