using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoeStore_Api.Models.IActionResult.Brand;

namespace ShoeStore_View.Pages.Orders
{
    public class OrdersModel : PageModel
    {
        private readonly static string tokenBot = "7904160123:AAHX0FjQi_X9vEkN8WviKzeLVTeRU9qRTuU";
        private readonly static string chatId = "6377418380";
        [BindProperty]
        public string BillId { get; set; }
        [BindProperty]
        public string Action { get; set; }
        public string status { get; set; }
        public string ErrorMes { get; set; }

        public List<BillResponse> Responses { get; set; } = new List<BillResponse>();
        public List<BillDetailResponse> DetailResponses { get; set; } = new List<BillDetailResponse>();
        public ShoeStore_View.Services.CallApi.IBillServices billServices { get; set; }
        public OrdersModel(ShoeStore_View.Services.CallApi.IBillServices billServices)
        {
            this.billServices = billServices;
        }
        public async Task<IActionResult> OnGetAsync(string Status)
        {
            var respone = await billServices.getMyBillAsync();
            Responses.Clear();
            switch (Status)
            {
                case null:

                    if (respone.IsSuccessStatusCode)
                    {
                        Responses = respone.Content.Where(x => x.Status == "BILL").ToList();
                    }
                    break;
                case "NEW":

                    if (respone.IsSuccessStatusCode)
                    {
                        Responses = respone.Content.Where(x => x.Status == "BILL").ToList();
                    }
                    break;
                case "WAIT":
                    if (respone.IsSuccessStatusCode)
                    {
                        Responses = respone.Content.Where(x => x.Status == "WAIT").ToList();
                    }
                    break;
                case "UNPAIDED":
                    if (respone.IsSuccessStatusCode)
                    {
                        Responses = respone.Content.Where(x => x.Paid == false && x.Status!="CANCEL").ToList();
                    }
                    break;
                case "SENDED":
                    if (respone.IsSuccessStatusCode)
                    {
                        Responses = respone.Content.Where(x => x.Status == "SENDED").ToList();
                    }
                    break;
                case "CANCEL":
                    if (respone.IsSuccessStatusCode)
                    {
                        Responses = respone.Content.Where(x => x.Status == "CANCEL").ToList();
                    }
                    break;
                default: break;

            }
            foreach (var item in Responses)
            {
                var res = billServices.getBillDetailAsync(item.BillId);
                DetailResponses.Add(res.Result.Content);
            }

            if (!respone.IsSuccessStatusCode && respone.Error.Content != null)
            {
                return RedirectToPage("/Error");
            }
            status = Status;
            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            string Status = "";
            switch (Action)
            {
                case "Pay":
                    var payment = await billServices.paymentAsync(new PaymentModel
                    {
                        BillId =BillId
                    });
                    if (!payment.IsSuccessStatusCode && payment.Error.Content != null)
                    {
                        ErrorMes = payment.Error.Content;
                    }
                    var bill = await billServices.getBillDetailAsync(BillId);
                    if (bill != null && bill.IsSuccessStatusCode)
                    {
                        var bilRes = bill.Content;
                        string message = "Order\n" +
                                "OrderId:" + bilRes.BillId + ".\n" +
                                "Email:" + bilRes.UserEmail + ".\n" +
                                "Total Price:" + bilRes.TotalPrice + ".\n" +
                                "Date:" + bilRes.OrderDate + ".\n" +
                                "have already paid";
                        SendMessageToTelegram(tokenBot, chatId, message);
                    }
                    break;
                case "Cancel":
                    Status = "CANCEL";
                    var responseUpdate = await billServices.CancelBillAsync(BillId);
                    if (!responseUpdate.IsSuccessStatusCode && responseUpdate.Error.Content != null)
                    {
                        ErrorMes = responseUpdate.Error.Content;
                    }
                    var billcancel = await billServices.getBillDetailAsync(BillId);
                    if (billcancel != null && billcancel.IsSuccessStatusCode)
                    {
                        var bilRes = billcancel.Content;
                        string message = "Order\n" +
                                "OrderId:" + bilRes.BillId + ".\n" +
                                "Email:" + bilRes.UserEmail + ".\n" +
                                "Total Price:" + bilRes.TotalPrice + ".\n" +
                                "Date:" + bilRes.OrderDate + ".\n" +
                                "have already canceled";
                        SendMessageToTelegram(tokenBot, chatId, message);
                    }
                    break;
                default:
                    break;
            }
            
            return await OnGetAsync(status);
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
