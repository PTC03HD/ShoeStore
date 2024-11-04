using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Models.IActionResult.CartItem
{
    public class UpdateCartItemModel
    {
        public string? cartItemId { get; set; }
        public int? orderQuantity { get; set; }

    }
}
