using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Models.IActionResult.Categories
{
    public class CreateReviewModel
    {
        public string? ProductId { get; set; }
        public int? Rating { get; set; }
        public string? ReviewContent { get; set; }
    }
}
