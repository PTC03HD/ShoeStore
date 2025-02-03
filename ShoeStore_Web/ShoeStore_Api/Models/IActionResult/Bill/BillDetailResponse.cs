using ShoeStore_Api.Models.IActionResult.Address;

namespace ShoeStore_Api.Models.IActionResult.Brand
{
    public class BillDetailResponse
    {
        public string BillId { get; set; } = null!;
        public DateTime? OrderDate { get; set; }
        public string? PaymentMethod { get; set; }
        public string? ShippingMethod { get; set; }
        public string? Status { get; set; }
        public double? TotalPrice { get; set; }
        public string? UserEmail { get; set; }
        public bool? Paid { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string? DiscountCode { get; set; }
        public AddressResponse? Address { get; set; }
        public virtual List<BillItemDetailResponse> BillItems { get; set; }
    }
}
