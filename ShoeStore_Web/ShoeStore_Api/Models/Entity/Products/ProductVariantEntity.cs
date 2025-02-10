using ShoeStore_Api.Models.IActionResult.Products;

namespace ShoeStore_Api.Models.Entity.Products
{
    public class ProductVariantEntity
    {
        public InputProductModel Product { get; set; }
        public IList<InputVariantModel> Variant { get; set; }
    }
}
