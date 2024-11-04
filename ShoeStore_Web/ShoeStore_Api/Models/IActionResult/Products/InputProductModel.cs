namespace ShoeStore_Api.Models.IActionResult.Products
{
    public class InputProductModel
    {
        public string? ProductId { get; set; }
        public string CategoryId { get; set; } = null!;
        public string BrandId { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public string ProductDescription { get; set; } = null!;
		public string? ProductImages { get; set; }
	}
}
