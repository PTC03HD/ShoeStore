using System.ComponentModel.DataAnnotations;

namespace ShoeStore_Api.Models.IActionResult.Address
{
    public class SetAddressDefaultModel
    {
        [Required(ErrorMessage = "AddressId is required")]
        public string AddressId { get; set; } = null!;


    }
}
