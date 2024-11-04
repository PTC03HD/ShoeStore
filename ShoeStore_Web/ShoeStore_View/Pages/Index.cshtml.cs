using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.IActionResult.Products;
using ShoeStore_View.Services.CallApi;
using ShoeStore_View.Services.Cookie;

namespace ShoeStore_View.Pages
{
    public class IndexModel : PageModel
    {
		[TempData]
		public string ErrorMessage { get; set; }
		public IList<ProductRespone> Products { get; set; } = new List<ProductRespone>();
		public IProductServices productServices { get; set; }
		public IndexModel(IProductServices productServices)
		{
			this.productServices = productServices;
		}

        public async Task OnGetAsync()
        {
			ErrorMessage = null;
			var filter = new FilterProductModel
			{
				PageNumber = 1,
				PageSize = 12
			};
			var response = await productServices.getAllAsync(filter);
			if (response != null && response.IsSuccessStatusCode)
			{
				Products = response.Content;
			}
			if (!string.IsNullOrEmpty(ErrorMessage))
			{
				ModelState.AddModelError(string.Empty, ErrorMessage);
			}
		}
    }
}
