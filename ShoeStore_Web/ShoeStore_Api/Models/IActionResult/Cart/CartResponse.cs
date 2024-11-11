using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Models.IActionResult.Brand
{
    public class CartResponse
    {
        public string BillId { get; set; } = null!;
        public double? TotalPrice { get; set; }
        public double? Discount { get; set; }
        public double? Delivery { get; set; }

        public string? DiscountCode { get; set; }

        public virtual List<BillItemDetailResponse> CartItems { get; set; }
    }
}
