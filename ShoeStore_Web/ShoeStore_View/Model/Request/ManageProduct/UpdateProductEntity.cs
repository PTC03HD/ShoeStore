using ShoeStore_Api.Models.IActionResult.ProductItems;
using ShoeStore_Api.Models.IActionResult.Products;

namespace ShoeStore_View.Model.Request.ManageProduct
{
    public class UpdateProductEntity
    {
        public string? ProductId { get; set; }
        public string CategoryId { get; set; } = null!;
        public string BrandId { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public string ProductDescription { get; set; } = null!;
        public IFormFile? ProductImages { get; set; }
        public ICollection<InputVariantModel>? Variants { get; set; }
        public virtual ICollection<InputProductItemModel>? ProductItems { get; set; }
    }
}
