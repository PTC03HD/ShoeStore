namespace ShoeStore_Api.Models.IActionResult.Products
{

    [Serializable]
    public class VariantRespone
    {
        public string? ProductId { get; set; }
        public string? VariantName { get; set; }
        public string? VariantId { get; set; }
        public IList<VariantOptionRespone> Options { get; set; }
        public bool? isDelete { get; set; }
    }
}
