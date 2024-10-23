using System.ComponentModel.DataAnnotations;

namespace ShoeStore_Api.Models.IActionResult.Categories
{
    public class UpdateDiscountModel
    {
        [Required(ErrorMessage = "DiscountId is required")]
        public string DiscountId { get; set; } = null!;



        [Required(ErrorMessage = "Description is required")]
        public string? DiscountDescription { get; set; }



        [Required(ErrorMessage = "Value dis is required")]
        public int DiscountValue { get; set; }



        [Required(ErrorMessage = "Unit dis is required")]
        public string? DiscountUnit { get; set; }



        [Required(ErrorMessage = "Start time is required")]
        public DateTime? StartDate { get; set; }



        [Required(ErrorMessage = "End time is required")]
        public DateTime? EndDate { get; set; }



        [Required(ErrorMessage = "Min is required")]
        public int? MinOrderValue { get; set; }



        [Required(ErrorMessage = "Max is required")]
        public int? MaxDiscountAmount { get; set; }
    }
}
