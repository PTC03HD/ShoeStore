using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using ShoeStore_Api.Models.Entity.Products;
using ShoeStore_Api.Models.IActionResult.Products;
using ShoeStore_View.Services.CallApi;

namespace ShoeStore_View.Pages.Admin.Manage.Products
{

    public class ProductManageModel : PageModel
    {
        [BindProperty]
        ProductVariantEntity inputProductVariants { get; set; }

        public String Message { get; set; } = "";
		public IList<ProductRespone> Products { get; set; } = new List<ProductRespone>();
        public IProductServices productServices { get; set; }
        public ProPagination Input { get; set; } = new ProPagination();
        public ProductManageModel(IProductServices productServices)
        {
            this.productServices = productServices;
        }
        public class ProPagination
        {
            public int pageNumber { get; set; } = 1;
            public int pageCount { get; set; }
            public int pageSize { get; set; } = 12;
        }

        public async Task<IActionResult> OnGetAsync(int? pageNum, int? pageSize)
        {
            var filter = new FilterProductModel
            {
                PageNumber = pageNum ?? Input.pageNumber,
                PageSize = pageSize ?? Input.pageSize,
            };
            var productResponse = await productServices.getAllAsync(filter);
            if (productResponse != null && productResponse.IsSuccessStatusCode)
            {
                Products = productResponse.Content.products.ToList();
				Input.pageCount = productResponse.Content.Total;
				Input.pageNumber = filter.PageNumber;
				Input.pageSize = filter.PageSize;
			}
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string ProductId, string Action)
        {
            if (Action.Equals("Delete"))
            {
                var productResponse = await productServices.DeleteProductAsync($"\"{ProductId}\"");
                if (productResponse != null && productResponse.IsSuccessStatusCode)
                {
                    TempData["Message"] = productResponse.Content.Message;
                }
            }
            return await OnGetAsync(null, null);
        }
    }
}
