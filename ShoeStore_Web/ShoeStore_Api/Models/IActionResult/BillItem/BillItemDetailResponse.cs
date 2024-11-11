using ShoeStore_Api.Models.IActionResult.ProductItems;
using ShoeStore_Api.Models.IActionResult.Products;
using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Models.IActionResult.Brand
{
    public class BillItemDetailResponse
    {
        public string BilItemId { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? BillId { get; set; }
        public int? OrderQuantity { get; set; }
        public double? Price { get; set; }
        public string? Img { get; set; }

        public Dictionary<string, string> Variants { get; set; }    
    }
}
