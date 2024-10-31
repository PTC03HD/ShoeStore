using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Models.IActionResult.Brand
{
    public class CreateBillItemModel
    {
        public string? BillId { get; set; }
        public string? ProductItemId { get; set; }
        public int? OrderQuantity { get; set; }
        public double? Price { get; set; }
    }
}
