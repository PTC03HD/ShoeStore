namespace ShoeStore_Api.Models.IActionResult.Products
{
	public class ProductPaginationModel
	{
		public int Total { get; set; }
		public IEnumerable<ProductRespone> products { get; set; }
	}
}
