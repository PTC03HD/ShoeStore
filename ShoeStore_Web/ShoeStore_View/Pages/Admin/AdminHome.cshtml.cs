using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Services.Brands;

namespace ShoeStore_View.Pages.Admin
{
    public class AdminHomeModel : PageModel
    {
        public ShoeStore_View.Services.CallApi.IBrandServices brandServices { get; set; }
        public AdminHomeModel(ShoeStore_View.Services.CallApi.IBrandServices brandServices)
        {
            this.brandServices = brandServices;
        }
        public async Task<IActionResult> OnGetAsync()
        {
            var respone = await brandServices.getAllAsync();
            if (!respone.IsSuccessStatusCode && respone.Error.Content != null)
            {
                return RedirectToPage("/Error");
            }
            return Page();
        }
    }
}
