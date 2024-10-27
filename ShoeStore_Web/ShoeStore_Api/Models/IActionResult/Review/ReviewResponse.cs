namespace ShoeStore_Api.Models.IActionResult.Categories
{
    public class ReviewResponse
    {
        public string ReviewId { get; set; } = null!;
        public string? ProductId { get; set; }
        public string? UserId { get; set; }
        public int? Rating { get; set; }
        public string? ReviewContent { get; set; }
        public bool IsDelete { get; set; }
    }
}
