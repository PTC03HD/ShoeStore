namespace ShoeStore_View.Model.Request.CreateProduct
{
    public class CreateProductEntity
    {
        public string CategoryId { get; set; } = null!;
        public string BrandId { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public string ProductDescription { get; set; } = null!;
        public IFormFile? ProductImages { get; set; }
    }
}
