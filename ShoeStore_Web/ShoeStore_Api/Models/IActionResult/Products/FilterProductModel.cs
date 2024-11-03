namespace ShoeStore_Api.Models.IActionResult.Products
{
    public class FilterProductModel
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string? Keyword { get; set; }
    }
}
