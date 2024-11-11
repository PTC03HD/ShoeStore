using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.IActionResult.Brand;
using ShoeStore_Api.Models.IActionResult.CartItem;
using ShoeStore_Api.Models.Tables;
using ShoeStore_Api.Services.Brands;
using ShoeStore_Api.Services.ProductItems;
using ShoeStore_Api.Services.Products;
using ShoeStore_Api.Services.Users;
using ShoeStore_Api.Services.VariantOptions;
using ShoeStore_Api.Services.Variants;
using System.Security.Claims;

namespace ShoeStore_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly IBillItemServices _billItemServices;
        private readonly IUserServices _userServices;
        private readonly IBillServices _billServices;
        private readonly IProductItemServices _productItemServices;
        private readonly IDiscountServices _discountServices;
        private readonly IProductServices _productServices;
        private readonly IVariantServices _variantServices;

        public CartController(IBillServices billServices, IUserServices userServices, IBillItemServices billItemServices, 
            IDiscountServices discountServices, IProductItemServices productItemServices,IProductServices productServices
            ,IVariantServices variantServices)
        {
            _billServices = billServices;
            _userServices = userServices;
            _billItemServices = billItemServices;
            _productItemServices = productItemServices;
            _discountServices = discountServices;
            _productServices = productServices; 
            _variantServices = variantServices;
        }

        [Authorize]
        [HttpPost]
        [Route("AddToCart")]
        public IActionResult AddtoCart([FromBody] AddToCartModel model)
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var userLogin = _userServices.GetUserByEmail(email);

            //check user have cart
            Bill cartExist = _billServices.GetBillByUserId(userLogin.UserId);
            if (cartExist == null)
            {
                //add cart 
                cartExist = new Bill()
                {
                    BillId = Guid.NewGuid().ToString(),
                    CreateDate = DateTime.Now,
                    Status = "CART",
                    IsDelete = false,
                    UserId = userLogin.UserId
                };
                try
                {
                    _billServices.AddBill(cartExist);
                }
                catch (Exception ex)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Cart creation failed! Please check Cart details and try again." });
                }
            }
            //add cart item
            ProductItem productItem;
            try
            {
                productItem = _productItemServices.GetProductItemById(model.ProductItemId);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid ProductItemId" });
            }

            //check productitem existed in cart ?
            var cartItemExist = _billItemServices.getBillItems().Where(x => x.ProductItemId == productItem.ProductItemId && x.IsDelete == false && x.BillId == cartExist.BillId).FirstOrDefault();
            if (cartItemExist != null)
            {
                cartItemExist.OrderQuantity += model.quantity;
            }

            BillItem cartItem = new BillItem()
            {
                BillItemId = Guid.NewGuid().ToString(),
                BillId = cartExist.BillId,
                ProductItemId = model.ProductItemId,
                OrderQuantity = model.quantity,
                Price = productItem.ProductPrice,
                IsDelete = false,
            };
            try
            {
                if (cartItemExist != null)
                {
                    _billItemServices.updateBillItem(cartItemExist);
                }
                else
                {
                    _billItemServices.AddBillItem(cartItem);
                }
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "CartItem creation failed! Please check CartItem details and try again." });
            }
            return Ok(new Response { Status = "Success", Message = "Add to cart successfully!" });
        }







        [Authorize]
        [HttpPost]
        [Route("UpdateCartItem")]
        public IActionResult updateCartItem([FromBody] UpdateCartItemModel model)
        {
            BillItem cartItem;
            try
            {
                cartItem = _billItemServices.getBillItemById(model.cartItemId);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid cartItemId" });
            }
            if (cartItem == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid cartItemId!Canot find CartItem follow your Id" });
            }
            cartItem.OrderQuantity = model.orderQuantity;
            try
            {
                _billItemServices.updateBillItem(cartItem);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "CartItem update failed! Please check CartItem details and try again." });
            }
            return Ok(new Response { Status = "Success", Message = "Update CartItem successfully!" });
        }

        [Authorize]
        [HttpPost]
        [Route("DeleteCartItem")]
        public IActionResult deleteCartItem(string cartItemId)
        {
            BillItem cartItem;
            try
            {
                cartItem = _billItemServices.getBillItemById(cartItemId);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid cartItemId" });
            }

            if (cartItem == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid cartItemId!Canot find CartItem follow your Id" });
            }
            try
            {
                _billItemServices.deleteBillItem(cartItemId);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "CartItem delete failed! Please check CartItem details and try again." });
            }
            return Ok(new Response { Status = "Success", Message = "Delete CartItem successfully!" });
        }

        [Authorize]
        [HttpGet]
        [Route("GetMyCart")]
        public IActionResult getMyCart()
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var userLogin = _userServices.GetUserByEmail(email);
            var cartRes = new CartResponse();
            double totalprice = 0;
            double delivery = 0;
            //check user have cart
            Bill cartExist = _billServices.GetBillByUserId(userLogin.UserId);
            if (cartExist == null)
            {
                return Ok(cartRes);
            }
            var billItems = _billItemServices.getBillItems().Where(x => x.BillId == cartExist.BillId);
            List<BillItemDetailResponse> billItemview = new List<BillItemDetailResponse>();
            foreach (var item in billItems)
            {
                var productItem = _productItemServices.GetProductItemById(item.ProductItemId);
                var variantOptions = _productItemServices.GetVariantOptionsByProductItemId(item.ProductItemId);
                Dictionary<string, string> variants = new Dictionary<string, string>();
                foreach (var item1 in variantOptions)
                {
                    var variant = _variantServices.getVariantById(item1.VariantId);
                    if (variant.IsDelete == false)
                        variants.Add(variant.VariantName, item1.Option);
                }
                var billItemRes = new BillItemDetailResponse
                {
                    BilItemId = item.BillItemId,
                    Name = _productServices.getProductById(productItem.ProductId).ProductName,
                    BillId = cartExist.BillId,
                    Img = productItem.VariantImg,
                    OrderQuantity = item.OrderQuantity,
                    Price = item.Price,
                    Variants = variants
                };
                totalprice = totalprice + (double)(item.Price * item.OrderQuantity);
                delivery = delivery+ (double)(item.OrderQuantity * 5);
                billItemview.Add(billItemRes);
            }

            //check discount
            var discount = _discountServices.getDiscountByCode(cartExist.DiscountCode);
            if (discount != null)
            {
                if (discount.DiscountUnit.Equals("PERCENT"))
                    cartRes.Discount = totalprice * discount.DiscountValue / 100;
                if (discount.DiscountUnit == "DOLA")
					cartRes.Discount = discount.DiscountValue;
            }
            cartExist.TotalPrice = totalprice;
            try
            {
                _billServices.UpdateBill(cartExist);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Total Price Update failed" });
            }
            cartRes.BillId = cartExist.BillId;
            cartRes.TotalPrice = cartExist.TotalPrice;
            cartRes.CartItems = billItemview;
            cartRes.DiscountCode = cartExist.DiscountCode;
            cartRes.Delivery = delivery;

            return Ok(cartRes);
        }

        [Authorize]
        [HttpPost]
        [Route("ApplyDiscount")]
        public IActionResult updateDiscountForCart([FromBody] UpdateCartModel model)
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var userLogin = _userServices.GetUserByEmail(email);
            //check user have cart
            Bill cartExist = _billServices.GetBillByUserId(userLogin.UserId);
            if (cartExist == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Cart doen't exist" });
            }
            //check discount
            var discount = _discountServices.getDiscountByCode(model.DiscountCode);
            if(discount ==null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid discountCode" });
            }
            if (discount.EndDate <= DateTime.Now || discount.MinOrderValue > cartExist.TotalPrice || discount.MaxDiscountAmount <= 0 || discount.IsDelete)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "This discount cannot use anymore" });
            }
            cartExist.DiscountCode = discount.DiscountCode;
            try
            {
                _billServices.UpdateBill(cartExist);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Apply disount failed! Please check CartItem details and try again." });
            }
            return Ok(new Response { Status = "Success", Message = "Apply successfully!" });
        }

    }
}
