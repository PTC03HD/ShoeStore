using ShoeStore_Api.Models.IActionResult.Brand;
using ShoeStore_Api.Models.IActionResult.Products;

namespace ShoeStore_Api.Models.IActionResult.ProductItems
{
    [Serializable]
    public class ProductItemRespone
    {
        public string? ProductId { get; set; }
        public string? Sku { get; set; }
        public int? StockQuantity { get; set; }
        public string? VariantImg { get; set; }
        public double? ProductPrice { get; set; }
        public string? ProductItemId { get; set; }
        public bool? isDelete { get; set; }
    }
}
