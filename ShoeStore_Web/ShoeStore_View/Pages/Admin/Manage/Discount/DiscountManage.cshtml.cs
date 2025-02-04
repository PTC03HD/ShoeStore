using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoeStore_Api.Models.IActionResult.Categories;
using ShoeStore_Api.Models.IActionResult.Products;
using ShoeStore_Api.Models.Tables;
using ShoeStore_Api.Services.Users;
using ShoeStore_View.Services.CallApi;

namespace ShoeStore_View.Pages.Admin.Manage.Discount
{
    public class DiscountManageModel : PageModel
    {
        [BindProperty]
        public string Action { get; set; }
        public string ErrorMes { get; set; }
        [BindProperty]
        public UpdateDiscountModel UpdateDiscount { get; set; }  
        [BindProperty]
        public CreateDiscountModel CreateDiscount { get; set; }
        public List<DiscountResponse> Responses { get; set; } = new List<DiscountResponse>();
        public List<ProductRespone> ProductResponses { get; set; } = new List<ProductRespone>();
        public ShoeStore_View.Services.CallApi.IDiscountServices discountServices { get; set; }
        public ShoeStore_View.Services.CallApi.IProductServices productServices { get; set; }
        public DiscountManageModel(ShoeStore_View.Services.CallApi.IDiscountServices discountServices, ShoeStore_View.Services.CallApi.IProductServices productServices) 
        {
            this.discountServices = discountServices;
            this.productServices = productServices;
        }
        public async Task<IActionResult> OnGetAsync()
        {
            var respone = await discountServices.getAllAsync();
            if (respone.IsSuccessStatusCode)
            {
                Responses = respone.Content.ToList();
            }
            if (!respone.IsSuccessStatusCode && respone.Error.Content != null)
            {
                return RedirectToPage("/Error");
            }
            FilterProductModel query = new FilterProductModel();
            var productRespone = await productServices.getAllAsync(query);
            if (productRespone.IsSuccessStatusCode)
            {
                ProductResponses = productRespone.Content.products.ToList();
            }
            if (!respone.IsSuccessStatusCode && respone.Error.Content != null)
            {
                return RedirectToPage("/Error");
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            CreateDiscount.MinOrderValue = 0;
            UpdateDiscount.MinOrderValue = 0;
            switch (Action)
            {
                case "Insert":
                    var responseInsert = await discountServices.CreateDiscountAsync(CreateDiscount);
                    if (!responseInsert.IsSuccessStatusCode && responseInsert.Error.Content != null)
                    {
                        ErrorMes = responseInsert.Error.Content;
                    }
                    else
                    {
                        ErrorMes = responseInsert.Content.Message;
                    }
                    break;
                case "Delete":
                    var responseDelete = await discountServices.DeleteDiscountAsync(UpdateDiscount.DiscountId);
                    if (!responseDelete.IsSuccessStatusCode && responseDelete.Error?.Content != null)
                    {
                        ErrorMes = responseDelete.Error.Content;
                    }
                    else
                    {
                        ErrorMes = responseDelete.Content.Message;
                    }
                    break;
                case "Update":
                    var responseUpdate = await discountServices.UpdateDiscountAsync(UpdateDiscount);
                    if (!responseUpdate.IsSuccessStatusCode && responseUpdate.Error.Content != null)
                    {
                        ErrorMes = responseUpdate.Error.Content;
                    }
                    else
                    {
                        ErrorMes = responseUpdate.Content.Message;
                    }
                    break;
                default:
                    break;
            }
            return await OnGetAsync();
        }
    }
}
