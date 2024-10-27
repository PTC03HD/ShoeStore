namespace ShoeStore_Api.Models.IActionResult.Categories
{
    public class DiscountResponse
    {
        public string DiscountId { get; set; } = null!;
        public string? DiscountDescription { get; set; }
        public int DiscountValue { get; set; }
        public string? DiscountUnit { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string DiscountCode { get; set; } = null!;
        public int? MinOrderValue { get; set; }
        public int? MaxDiscountAmount { get; set; }
    }
}
