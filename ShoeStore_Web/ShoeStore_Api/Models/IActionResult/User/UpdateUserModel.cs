namespace ShoeStore_Api.Models.IActionResult.User
{
    public class UpdateUserModel
    {
        public string? Picture { get; set; }
        public string? Username { get; set; }
        public string? Fullname { get; set; }
        public string? Phonenumber { get; set; }
        public string? Gender { get; set; }
        public DateTime? Dob { get; set; }
    }
}
