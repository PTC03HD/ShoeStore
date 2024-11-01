namespace ShoeStore_Api.Models.IActionResult.ProductItems
{
    public class UpdateProductItemModel
    {
        public string? ProductId { get; set; }
        public string? Sku { get; set; }
        public int? StockQuantity { get; set; }
        public string? VariantImg { get; set; }
        public double? ProductPrice { get; set; }
        public string? ProductItemId { get; set; } = null!;
        public IDictionary<string, bool> variantOptionIds { get; set; }
    }
}
