using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.IActionResult.Brand;
using ShoeStore_Api.Models.IActionResult.Categories;
using ShoeStore_Api.Models.Tables;
using ShoeStore_Api.Services.Users;
using ShoeStore_View.Services.CallApi;

namespace ShoeStore_View.Pages.Admin.Manage.Orders
{
    public class OrderManageModel : PageModel
    {
        
        [BindProperty]
        public string BillId { get; set; }
        [BindProperty]
        public string Action { get; set; }
        public string ErrorMes { get; set; }
        public int TotalCompleted { get; set; }
        public int TotalNew { get; set; }
        public double TotalPrice { get; set; } = 0;

        public List<BillResponse> Responses { get; set; } = new List<BillResponse>();
        public List<BillDetailResponse> DetailResponses { get; set; } = new List<BillDetailResponse>();
        public ShoeStore_View.Services.CallApi.IBillServices billServices { get; set; }
        public OrderManageModel(ShoeStore_View.Services.CallApi.IBillServices billServices)
        {
            this.billServices = billServices;
        }
        public async Task<IActionResult> OnGetAsync(string Status)
        {
            var respone = await billServices.getAllBillsAsync();
            Responses.Clear();
            switch (Status)
            {
                case null:
                   
                    if (respone.IsSuccessStatusCode)
                    {
                        Responses = respone.Content.Where(x=>x.Status=="BILL").ToList();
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
                        Responses = respone.Content.Where(x => x.Paid == false).ToList();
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
            TotalCompleted = respone.Content.Where(x => x.Status == "SENDED").ToList().Count;
            TotalNew = respone.Content.Where(x => x.Status == "BILL").ToList().Count;
            foreach (var item in respone.Content.Where(x => x.Status == "SENDED").ToList())
            {
                TotalPrice = (double)(item.TotalPrice) + TotalPrice;
            }
            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            string Status="";
            switch (Action)
            {
                case "Confirm":
                    Status = "WAIT";
                    break;
                case "Cancel":
                    Status = "CANCEL";
                    break;
                case "Send":
                    Status = "SENDED";
                    break;
                default:
                    break;
            }
            var responseUpdate = await billServices.updateBillAsync(new ShoeStore_Api.Models.IActionResult.Brand.SetStatusModel
            {
                BillId = BillId,
                Status = Status
            });
            if (!responseUpdate.IsSuccessStatusCode && responseUpdate.Error.Content != null)
            {
                ErrorMes = responseUpdate.Error.Content;
            }

            return await OnGetAsync(Status);
        }
    }
}
