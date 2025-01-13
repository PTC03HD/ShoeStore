namespace ShoeStore_Api.Models.IActionResult.Products
{
    public class FilterProductModel
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string? Keyword { get; set; }
        public string? BrandName { get; set; }
        public string? CategoryName { get; set; }
        public string? searchKeyword { get; set; }
        public string? sortOrder { get; set; }
        public decimal? minPrice { get; set; }
        public string? productId { get; set; }
        public decimal? maxPrice { get; set; }
    }
}
