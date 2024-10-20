using System.ComponentModel.DataAnnotations;

namespace ShoeStore_Api.Models.IActionResult.Brand
{
    public class SetAddressDefaultModel
    {
        [Required(ErrorMessage = "AddressId is required")]
        public string AddressId { get; set; } = null!;

        [Required(ErrorMessage = "UserId is required")]
        public string UserId { get; set; } = null!;
    }
}
