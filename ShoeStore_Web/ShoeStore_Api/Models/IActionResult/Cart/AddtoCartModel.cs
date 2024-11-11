using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Models.IActionResult.Brand
{
    public class AddToCartModel
    {
        public virtual string ProductItemId { get; set; }
        public virtual int quantity { get; set; }
    }
}
