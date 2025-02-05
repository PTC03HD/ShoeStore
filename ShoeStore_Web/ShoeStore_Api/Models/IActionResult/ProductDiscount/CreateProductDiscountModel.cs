using System.ComponentModel.DataAnnotations;

namespace ShoeStore_Api.Models.IActionResult.ProductDiscount
{
    public class AddProductDiscountModel
    {
        [Required(ErrorMessage = "DiscountId is required")]
        public string? Discountid { get; set; }

        [Required(ErrorMessage = "ProductIds is required")]
        public List<string> productIds { get; set; }
    }
}
