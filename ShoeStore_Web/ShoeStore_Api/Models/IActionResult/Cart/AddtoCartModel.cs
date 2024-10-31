using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Models.IActionResult.Brand
{
    public class AddToCartModel
    {
        public virtual List<string> ProductItemIds { get; set; }
    }
}
