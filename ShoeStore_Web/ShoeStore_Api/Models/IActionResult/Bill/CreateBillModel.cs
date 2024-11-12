namespace ShoeStore_Api.Models.IActionResult.Brand
{
    public class CreateBillModel
    {
        public string? PaymentMethod { get; set; }
        public string? ShippingMethod { get; set; }

        public double? delivery {  get; set; }
    }
}
