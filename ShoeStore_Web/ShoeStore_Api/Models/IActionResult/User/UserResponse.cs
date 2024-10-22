namespace ShoeStore_Api.Models.IActionResult.Categories
{
    public class UserResponse
    {
        public string UserId { get; set; } = null!;
        public string Username { get; set; } = null!;
        public string UserEmail { get; set; } = null!;
        public string UserPassword { get; set; } = null!;
        public string? UserPicture { get; set; }
        public bool IsAdmin { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }
    }
}
