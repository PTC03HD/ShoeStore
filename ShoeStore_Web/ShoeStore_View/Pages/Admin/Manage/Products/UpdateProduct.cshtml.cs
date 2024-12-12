using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ShoeStore_View.Services.CallApi;

namespace ShoeStore_View.Pages.Admin.Manage.Products
{
    public class UpdateProductModel : PageModel
    {
        public IProductServices productServices { get; set; }
        private readonly IBrandServices brandServices;
        private readonly ICategoryServices categoryServices;

        public IList<SelectListItem> Brands { get; set; } = new List<SelectListItem>();
        public IList<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
        public UpdateProductModel(IProductServices productServices, IBrandServices brandServices, ICategoryServices categoryServices)
        {
            this.productServices = productServices;
            this.brandServices = brandServices;
            this.categoryServices = categoryServices;
        }


        public async Task<IActionResult> OnGetAsync()
        {
            var brandResponse = await brandServices.getAllAsync();
            var categoryRespone = await categoryServices.getAllAsync();

            if (brandResponse != null && brandResponse.IsSuccessStatusCode)
            {
                Brands = brandResponse.Content.Select(b => new SelectListItem
                {
                    Value = b.Id,
                    Text = b.Name
                }).ToList();
            }
            if (categoryRespone != null && categoryRespone.IsSuccessStatusCode)
            {
                Categories = categoryRespone.Content.Select(c => new SelectListItem
                {
                    Value = c.Id,
                    Text = c.Name
                }).ToList();
            }
            return Page();
        }
    }
}
