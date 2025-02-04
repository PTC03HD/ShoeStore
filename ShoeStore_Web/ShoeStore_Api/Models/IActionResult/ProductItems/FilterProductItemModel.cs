namespace ShoeStore_Api.Models.IActionResult.ProductItems
{
    public class FilterProductItemModel
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string? productId { get; set; }
    }
}
