namespace ShoeStore_Api.Models.IActionResult.ProductItems
{
    public class ProductItemPaginationModel
    {
        public int Total { get; set; }
        public IEnumerable<ProductItemRespone> ProductItems { get; set; }
    }
}
