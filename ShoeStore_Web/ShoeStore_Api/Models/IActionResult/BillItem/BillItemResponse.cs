using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Models.IActionResult.Brand
{
    public class BillItemResponse
    {
        public string BillItemId { get; set; } = null!;
        public string? BillId { get; set; }
        public string? ProductItemId { get; set; }
        public int? OrderQuantity { get; set; }
        public double? Price { get; set; }
        public virtual ProductItem? ProductItem { get; set; }

    }
}
