namespace ShoeStore_Api.Models.IActionResult.Products
{
    public class InputVariantModel
    {
        public string? productId {  get; set; }
        public string? VariantId { get; set; } = null;
        public string? VariantName { get; set; }
        public ICollection<InputVariantOptionModel> Options { get; set; }
        public bool IsDelete { get; set; } = false;
    }
}
