using System.ComponentModel.DataAnnotations;

namespace ShoeStore_Api.Models.IActionResult.Brand
{
    public class AddressResponse
    {
        public string PhoneNumber { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Province { get; set; } = null!;
        public string City { get; set; } = null!;
        public string District { get; set; } = null!;
        public string Ward { get; set; } = null!;
        public string Country { get; set; } = null!;
        public string ZipCode { get; set; } = null!;
        public string AddressId { get; set; } = null!;
        public string? UserId { get; set; }=null!;

        public bool? IsDefault { get; set; } = null!;
    }
}
