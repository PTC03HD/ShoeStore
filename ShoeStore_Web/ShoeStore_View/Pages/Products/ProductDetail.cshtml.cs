using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoeStore_Api.Models.IActionResult.Brand;
using ShoeStore_Api.Models.IActionResult.ProductItems;
using ShoeStore_Api.Models.IActionResult.Products;
using ShoeStore_View.Services.CallApi;

namespace ShoeStore_View.Pages.Products
{
    public class ProductDetailModel : PageModel
    {

        public string Mes { get; set; }
        [BindProperty]
        public string ProductItemId { get; set; }
        [BindProperty]
        public int Quantity { get; set; }
        public string Size { get; set; }
        public string Color { get; set; }

        public bool IsActive { get; set; }

        public ProductItemRespone itemRes { get; set; }
        public List<string> OptionIds { get; set; } = new List<string>();
        public ProductDetailRespone ProductDetailRespone { get; set; }
        public IProductItemServices ProductItemServices { get; set; }
        public ICartServices CartServices { get; set; }

        public ProductDetailModel(IProductItemServices productItemServices, ICartServices cartServices)
        {
            this.ProductItemServices = productItemServices;
            this.CartServices = cartServices;
        }

        public async Task<IActionResult> OnGetAsync(string productId, string size, string color)
        {
            Size = size;
            Color = color;
            var response = await ProductItemServices.getProductDetailAsync(productId);
            if (response != null && response.IsSuccessStatusCode)
            {
                ProductDetailRespone = response.Content;
            }

            if (!response.IsSuccessStatusCode && response.Error.Content != null)
            {
                return RedirectToPage("/Error");
            }
            if (Size != null && Color != null)
            {
                OptionIds.Add(Size);
                OptionIds.Add(Color);
            }

            if (OptionIds.Count == 0)
            {
                itemRes = ProductDetailRespone.productItems.FirstOrDefault();
                foreach (var item in itemRes.variantsOfProduct)
                {
                    OptionIds.Add(item.Value.VariantOptionId);
                }

            }
            else
            {
                foreach (var item in ProductDetailRespone.productItems)
                {
                    bool isFind = true;
                    foreach (var item1 in item.variantsOfProduct)
                    {
                        if (!OptionIds.Contains(item1.Value.VariantOptionId))
                        {
                            isFind = false;
                        }
                    }
                    if (isFind)
                    {
                        itemRes = item;
                        isFind = false;
                    }
                }
            }


            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            var response = await CartServices.addtoCartAsync(new AddToCartModel
            {
                ProductItemId = ProductItemId,
                quantity = Quantity
            });

            if (!response.IsSuccessStatusCode && response.Error.Content != null)
            {
                return RedirectToPage("/Error");
            }
            return Redirect("/Cart");
        }
    }
}
