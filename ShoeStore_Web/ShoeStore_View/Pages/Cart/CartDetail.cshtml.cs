using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.IActionResult.Brand;
using ShoeStore_Api.Models.Tables;
using ShoeStore_View.Services.CallApi;
using System.Net.NetworkInformation;

namespace ShoeStore_View.Pages.Cart
{
	public class CartDetailModel : PageModel
    {
        [BindProperty]
        public string Action { get; set; }
        [BindProperty]
        public string CartItemId { get; set; }
        [BindProperty]
        public string BillId { get; set; }

        [BindProperty]
        public string ErrorMes { get; set; }

        [BindProperty]
        public int Quantity { get; set; } = 0;

        [BindProperty]
        public string Code { get; set; }
        public double Total { get; set; } = 0;
        public CartResponse Cart { get; set; }
        public ShoeStore_View.Services.CallApi.ICartServices cartServices { get; set; }
        public CartDetailModel( ICartServices cartServices)
        {
            this.cartServices = cartServices;
        }
        public async Task<IActionResult> OnGetAsync()
        {
            var response = await cartServices.getMyCartAsync();
            if (response != null && response.IsSuccessStatusCode)
            {
                Cart = response.Content;
            }


            if (!response.IsSuccessStatusCode && response.Error.Content != null)
            {
                return RedirectToPage("/Error");
            }

            if(Cart.Discount!=null)
            Total = (double)(Cart.TotalPrice - Cart.Discount);
            else
            {
				Total = (double)(Cart.TotalPrice);
			}
            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            switch (Action)
            {
                case "Update":
                    var updateResponse = await cartServices.updateCartAsync(new ShoeStore_Api.Models.IActionResult.CartItem.UpdateCartItemModel
                    {
                        cartItemId = CartItemId,
                        orderQuantity = Quantity
                    });
                    if (!updateResponse.IsSuccessStatusCode && updateResponse.Error.Content != null)
                    {
                        return RedirectToPage("/Error");
                    }
                    break;
                case "Delete":
                    var deleteResponse = await cartServices.deleteCartAsync(CartItemId);
                    if (!deleteResponse.IsSuccessStatusCode && deleteResponse.Error.Content != null)
                    {
                        ErrorMes = deleteResponse.Error.Content;
                    }
                    break;
                case "Apply Coupon":
                    var applyResponse = await cartServices.ApplyDiscountAsync(new ShoeStore_Api.Models.IActionResult.CartItem.UpdateCartModel
                    {
                        BillId = BillId,
                        DiscountCode = Code
                    });
                    if (!applyResponse.IsSuccessStatusCode && applyResponse.Error.Content != null)
                    {
                        ErrorMes = applyResponse.Error.Content;
                    }
                    break;
                case "Checkout":

                    return Redirect("/Checkout");
                default:
                    break;
            }
            return await OnGetAsync();
        }
    }
}
