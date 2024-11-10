using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Models.IActionResult.Products
{
	public class ProductDetailRespone
	{
		public string ProductName { get; set; } = null!;
		public string ProductDescription { get; set; } = null!;
		public string ProductId { get; set; } = null!;
		public Dictionary<string,List<>>
		public string? ProductImages { get; set; }
		public double Price { get; set; }
	}
}
