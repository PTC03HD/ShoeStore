using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ShoeStore_Api.Models.IActionResult.ProductItems
{
    public class InputProductItemModel
    {
        public string ProductItemId { get; set; } = null!;
        public string? ProductId { get; set; }
        public string? Sku { get; set; }
        public int? StockQuantity { get; set; }
        public string? VariantImg { get; set; }
        public double? ProductPrice { get; set; }
        public IEnumerable<string>? variantOptionIds { get; set; }
        public bool? isDelete { get; set; }
    }
}
