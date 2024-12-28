using ShoeStore_Api.Models.IActionResult.Products;

namespace ShoeStore_View.Model.Request.CreateProduct
{
    public class CreateProductVariantEntity
    {
        public CreateProductEntity Product { get; set; }
        public IList<CreateVariantEntity>? Variant { get; set; }
    }
}
