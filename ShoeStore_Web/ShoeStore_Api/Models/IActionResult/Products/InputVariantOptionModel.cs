namespace ShoeStore_Api.Models.IActionResult.Products
{
    public class InputVariantOptionModel
    {
        public string? variantId { get; set; }
        public string? VariantOptionId { get; set; }
        public string? Option { get; set; }
        public bool? Status { get; set; }
        public bool? isDelete { get; set; }
    }
}
