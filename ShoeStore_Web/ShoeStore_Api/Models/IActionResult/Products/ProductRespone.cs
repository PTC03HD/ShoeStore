using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Models.IActionResult.Products
{
	public class ProductRespone
	{
		public IActionResult.Categories.CategoryResponse Category { get; set; } = null!;
		public IActionResult.Brand.BrandResponse Brand { get; set; } = null!;
		public string ProductName { get; set; } = null!;
		public string ProductDescription { get; set; } = null!;
		public string ProductId { get; set; } = null!;
		public DateTime? CreateDate { get; set; }
		public DateTime? UpdateDate { get; set; }
		public string? ProductImages { get; set; }
		public string productPriceRange { get; set; }
	}
}
