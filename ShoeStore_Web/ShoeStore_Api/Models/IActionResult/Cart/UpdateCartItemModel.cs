using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Models.IActionResult.CartItem
{
    public class UpdateCartModel
    {
        public string BillId { get; set; } = null!;
        public string? DiscountCode { get; set; }
    }
}
