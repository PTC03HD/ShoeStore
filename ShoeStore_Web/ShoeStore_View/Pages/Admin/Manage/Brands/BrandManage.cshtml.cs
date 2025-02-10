using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoeStore_Api.Models.IActionResult.Brand;
using ShoeStore_Api.Models.IActionResult.User;
using ShoeStore_Api.Models.Tables;
using ShoeStore_Api.Services.Users;
using ShoeStore_View.Services.CallApi;

namespace ShoeStore_View.Pages.Admin.Manage.Users
{
    public class BrandManageModel : PageModel
    {

        [BindProperty]
        public CreateBrandModel createBrand { get; set; }
        [BindProperty]
        public UpdateBrandModel updateBrand { get; set; }

        [BindProperty]
        public string BrandId { get; set; }
        [BindProperty]
        public string Action { get; set; }
        public string ErrorMes { get; set; }
        public class CreateBrandModel
        {
            public string Name { get; set; }
        }
        public class UpdateBrandModel
        {
            public string Name { get; set; }
        }
        public List<BrandResponse> Responses { get; set; } = new List<BrandResponse>();
        public ShoeStore_View.Services.CallApi.IBrandServices brandServices { get; set; }
        public BrandManageModel(ShoeStore_View.Services.CallApi.IBrandServices brandServices)
        {
            this.brandServices = brandServices;
        }
        public async Task<IActionResult> OnGetAsync()
        {

            var respone = await brandServices.getAllAsync();
            if (respone.IsSuccessStatusCode)
            {
                Responses = respone.Content;
            }
            if (!respone.IsSuccessStatusCode && respone.Error.Content != null)
            {
                return RedirectToPage("/Error");
            }
            return Page();
        }
        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            switch (Action)
            {
                case "Insert":
                    var responseInsert = await brandServices.CreateBrandAsync(new ShoeStore_Api.Models.IActionResult.Brand.CreateBrandModel
                    {
                        Name = createBrand.Name
                    });
                    
                    if (!responseInsert.IsSuccessStatusCode && responseInsert.Error.Content != null)
                    {
                        ErrorMes = responseInsert.Error.Content;
                    }
                    else
                    {
                        ErrorMes = "Insert successfully!";
                    }
                    break;
                case "Delete":
                    var responseDelete = await brandServices.DeleteBrandAsync(BrandId);

                    if (!responseDelete.IsSuccessStatusCode && responseDelete.Error?.Content != null)
                    {
                        ErrorMes = responseDelete.Error.Content;
                    }
                    else
                    {
                        ErrorMes = "Delete successfully!";
                    }
                    break;
                case "Update":
                    var responseUpdate = await brandServices.UpdateBrandAsync(new ShoeStore_Api.Models.IActionResult.Brand.UpdateBrandModel
                    {
                        Id   = BrandId,
                        Name = updateBrand.Name
                    });

                    if (!responseUpdate.IsSuccessStatusCode && responseUpdate.Error.Content != null)
                    {
                        ErrorMes = responseUpdate.Error.Content;
                    }
                    else
                    {
                        ErrorMes = "Update successfully!";
                    }
                    break;
                default:
                    break;
            }

            return await OnGetAsync();
        }
    }
}
