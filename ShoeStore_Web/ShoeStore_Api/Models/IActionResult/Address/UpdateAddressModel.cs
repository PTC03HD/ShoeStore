using System.ComponentModel.DataAnnotations;

namespace ShoeStore_Api.Models.IActionResult.Brand
{
    public class UpdateAddressModel
    {
        [Required(ErrorMessage = "AddressId is required")]
        public string AddressId { get; set; } = null!;
        [Required(ErrorMessage = "Phone is required")]
        public string PhoneNumber { get; set; } = null!;

        [Required(ErrorMessage = "Fullname is required")]
        public string FullName { get; set; } = null!;

        public string Province { get; set; } = null!;
        public string City { get; set; } = null!;
        public string District { get; set; } = null!;
        public string Ward { get; set; } = null!;

        [Required(ErrorMessage = "Country is required")]
        public string Country { get; set; } = null!;


        [Required(ErrorMessage = "Zipcode is required")]
        public string ZipCode { get; set; } = null!;
        [Required(ErrorMessage = "UserId is required")]
        public string? UserId { get; set; } = null!;
    }
}
