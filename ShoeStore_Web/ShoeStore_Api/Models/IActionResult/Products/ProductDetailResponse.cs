using ShoeStore_Api.Models.IActionResult.ProductItems;
using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Models.IActionResult.Products
{
	public class ProductDetailRespone
	{
		public string ProductName { get; set; } = null!;
		public string ProductDescription { get; set; } = null!;
		public string ProductId { get; set; } = null!;
		public Dictionary<string,List<VariantOptionRespone>> variants { get; set; }
		public string? ProductImages { get; set; }
		public List<ProductItemRespone> productItems {  get; set; }
	}
}
