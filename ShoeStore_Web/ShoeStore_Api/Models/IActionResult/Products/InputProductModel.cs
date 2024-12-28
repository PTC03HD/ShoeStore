using ShoeStore_Api.Models.IActionResult.ProductItems;
using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Models.IActionResult.Products
{
    public class InputProductModel
    {
        public string? ProductId { get; set; }
        public string CategoryId { get; set; } = null!;
        public string BrandId { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public string ProductDescription { get; set; } = null!;
		public string? ProductImages { get; set; }
        public ICollection<InputVariantModel> Variants { get; set; }
        public virtual ICollection<InputProductItemModel> ProductItems { get; set; }
    }
}
