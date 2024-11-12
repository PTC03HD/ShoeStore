using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoeStore_Api.Models.IActionResult.Brand;
using ShoeStore_Api.Models.Tables;
using ShoeStore_View.Services.CallApi;

namespace ShoeStore_View.Pages.Checkout
{
    public class CheckoutModel : PageModel
    {

        private readonly static string tokenBot = "7904160123:AAHX0FjQi_X9vEkN8WviKzeLVTeRU9qRTuU";
        private readonly static string chatId = "6377418380";

        public double Total { get; set; } = 0;
        public double SubTotal { get; set; } = 0;
        [BindProperty]
        public string shippingMethod { get; set; }
        [BindProperty]
        public string Action { get; set; }

        [BindProperty]
        public string AddressId { get; set; }

        [BindProperty]
        public string paymentMethod { get; set; }
        public CartResponse Cart { get; set; }
        public BillDetailResponse BillDetail { get; set; }
        public List<AddressResponse> AddressResponses { get; set; }
        public ShoeStore_View.Services.CallApi.IAddressServices addressServices { get; set; }
        public ShoeStore_View.Services.CallApi.IBillServices billServices { get; set; }
        public ShoeStore_View.Services.CallApi.ICartServices cartServices { get; set; }
        public CheckoutModel(IAddressServices addressServices, IBillServices billServices, ICartServices cartServices)
        {
            this.addressServices = addressServices;
            this.billServices = billServices;
            this.cartServices = cartServices;
        }
        public async Task<IActionResult> OnGetAsync()
        {
            var response = await addressServices.getAllMyAddressAsync();
            if (response != null && response.IsSuccessStatusCode)
            {
                AddressResponses = response.Content;
            }
            if (!response.IsSuccessStatusCode && response.Error.Content != null)
            {
                return RedirectToPage("/Error");
            }
            var cartRes = await cartServices.getMyCartAsync();
            if (cartRes != null && cartRes.IsSuccessStatusCode)
            {
                Cart = cartRes.Content;
            }
            if (!cartRes.IsSuccessStatusCode && cartRes.Error.Content != null)
            {
                return RedirectToPage("/Error");
            }
            if (Cart.Discount != null)
                SubTotal = (double)(Cart.TotalPrice - Cart.Discount);
            else SubTotal = (double)Cart.TotalPrice;
            Total = (double)(SubTotal + Cart.Delivery);
            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            switch (Action)
            {
                case "Place an order":
                    var cartRes = await cartServices.getMyCartAsync();
                    if (cartRes != null && cartRes.IsSuccessStatusCode)
                    {
                        Cart = cartRes.Content;
                    }
                    var responsePlace = await billServices.createBillAsync(new CreateBillModel()
                    {
                        ShippingMethod = "Standard Shipping",
                        PaymentMethod = paymentMethod,
                        delivery = Cart.Delivery,
                    });

                    if (!responsePlace.IsSuccessStatusCode && responsePlace.Error.Content != null)
                    {
                        return RedirectToPage("/Error");
                    }
                    var billRes = await billServices.getBillDetailAsync(Cart.BillId);
                    if (billRes != null && billRes.IsSuccessStatusCode)
                    {
                        var bill = billRes.Content;
                        string message = "New Order\n" +
                                "OrderId:" + bill.BillId + ".\n" +
                                "Email:" + bill.UserEmail + ".\n" +
                                "Total Price:" + bill.TotalPrice +".\n" +
                                "Date:" + bill.OrderDate + ".\n" +
                                "Payment Method" + bill.PaymentMethod + ".\n" +
                                "Shipping Method" + bill.ShippingMethod + ".";
                        SendMessageToTelegram(tokenBot, chatId, message);
                    }
                    

                    return Redirect("/Orders");
                case "SetDefault":
                    var response = await addressServices.setDefaultAddressAsync(new SetAddressDefaultModel
                    {
                        AddressId = AddressId,
                    });

                    if (!response.IsSuccessStatusCode && response.Error.Content != null)
                    {
                        return RedirectToPage("/Error");
                    }
                    break;
                default: break;
            }
            return await OnGetAsync();
        }
        static async Task SendMessageToTelegram(string botToken, string chatId, string message)
        {
            string url = $"https://api.telegram.org/bot{botToken}/sendMessage";

            using (HttpClient client = new HttpClient())
            {
                var parameters = new FormUrlEncodedContent(new[]
                {
                new KeyValuePair<string, string>("chat_id", chatId),
                new KeyValuePair<string, string>("text", message)
            });

                HttpResponseMessage response = await client.PostAsync(url, parameters);

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("Gửi tin nhắn thành công!");
                }
                else
                {
                    Console.WriteLine("Có lỗi xảy ra khi gửi tin nhắn.");
                }
            }
        }
    }
}
