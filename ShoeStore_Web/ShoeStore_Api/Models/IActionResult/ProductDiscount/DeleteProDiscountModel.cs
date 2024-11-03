using ShoeStore_Api.Models.Tables;
using System.ComponentModel.DataAnnotations;

namespace ShoeStore_Api.Models.IActionResult.Categories
{
    public class DeleteProDiscountModel
    {
        [Required(ErrorMessage = "DiscountId is required")]
        public string? Discountid { get; set; }

        [Required(ErrorMessage = "ProductId is required")]
        public string? ProductId { get; set; }
    }
}
