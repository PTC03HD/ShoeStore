using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.IActionResult.Discount;
using ShoeStore_Api.Models.IActionResult.ProductDiscount;
using ShoeStore_Api.Models.Tables;
using ShoeStore_Api.Services.Brands;
using ShoeStore_Api.Services.ProductItems;
using ShoeStore_Api.Services.Products;
using ShoeStore_Api.Services.Users;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ShoeStore_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiscountController : ControllerBase
    {
        private readonly IDiscountServices _discountServices;
        private readonly IProductServices _productServices;
        private readonly IBillItemServices _billItemServices;
        private readonly IBillServices _billServices;
        private readonly IProductItemServices _productItemServices;
        public DiscountController(IDiscountServices discountServices, IProductServices productServices
            , IBillItemServices billItemServices, IBillServices billServices
            , IProductItemServices productItemServices)
        {
            _discountServices = discountServices;
            _productServices = productServices;
            _billItemServices = billItemServices;
            _billServices = billServices;
            _productItemServices = productItemServices;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        [Route("All")]
        public IActionResult getAll()
        {
            try
            {
                var discounts = _discountServices.getDiscounts();
                List<DiscountResponse> discountView = new List<DiscountResponse>();
                foreach (var item in discounts)
                {
                    discountView.Add(new DiscountResponse
                    {
                        DiscountId = item.DiscountId,
                        DiscountDescription = item.DiscountDescription,
                        DiscountValue = item.DiscountValue,
                        DiscountUnit = item.DiscountUnit,
                        StartDate = item.StartDate,
                        EndDate = item.EndDate,
                        DiscountCode = item.DiscountCode,
                        MinOrderValue = item.MinOrderValue,
                        MaxDiscountAmount = item.MaxDiscountAmount,
                    });
                }
                return Ok(discountView);
            }
            catch (Exception ex)
            {
                return BadRequest(new Response { Status = "Error", Message = "Error at get all address!Check again!" });
            }

        }



        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Route("Create")]
        public IActionResult createDiscount([FromBody] CreateDiscountModel model)
        {
            Discount discount = new Discount()
            {
                DiscountId = Guid.NewGuid().ToString(),
                DiscountDescription = model.DiscountDescription,
                DiscountValue = model.DiscountValue,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                DiscountUnit = model.DiscountUnit,
                DiscountCode = Guid.NewGuid().ToString("N").Substring(0, 10),
                MinOrderValue = model.MinOrderValue,
                MaxDiscountAmount = model.MaxDiscountAmount,
                IsDelete = false
            };
            try
            {
                _discountServices.AddDiscount(discount);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Discount creation failed! Please check Discount details and try again." });
            }



            return Ok(new Response { Status = "Success", Message = "Discount created successfully!" });
        }


        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Route("AddProDis")]
        public IActionResult AddProductDiscountFromDiscount([FromBody] AddProductDiscountModel model)
        {
            var discount = _discountServices.getDiscountById(model.Discountid);
            if (discount == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Discount doesn't existed!" });
            }
            foreach (var item in model.productIds)
            {
                var product = _productServices.getProductById(item);
                if (product == null)
                    return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Product doesn't existed!" });
            }
            try
            {
                foreach (var item in model.productIds)
                {
                    ProductDiscount productDiscount = new ProductDiscount
                    {
                        ProductId = item,
                        DiscountId = model.Discountid
                    };
                    _discountServices.AddProductDiscount(productDiscount);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Product Discount creation failed! Please check Discount details and try again." });
            }
            return Ok(new Response { Status = "Success", Message = "ProductDiscount created successfully!" });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Route("RemoveProDis")]
        public IActionResult RemoveProductDiscountFromDiscount([FromBody] DeleteProDiscountModel model)
        {
            var discount = _discountServices.getDiscountById(model.Discountid);
            if (discount == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Discount doesn't existed!" });
            }
            var product = _productServices.getProductById(model.ProductId);
            if (product == null)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Product doesn't existed!" });
            ProductDiscount productDiscount = new ProductDiscount
            {
                ProductId = model.ProductId,
                DiscountId = model.Discountid
            };
            try
            {
                _discountServices.DeleteProductDiscount(productDiscount);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Product Discount delete failed! Please check Discount details and try again." });
            }
            return Ok(new Response { Status = "Success", Message = "ProductDiscount delete successfully!" });
        }


        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Route("Update")]
        public IActionResult updateDiscount([FromBody] UpdateDiscountModel model)
        {
            var discountExist = _discountServices.getDiscountById(model.DiscountId);
            if (discountExist == null)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Discount doesn't existed!" });
            discountExist.DiscountDescription = model.DiscountDescription;
            discountExist.DiscountValue = model.DiscountValue;
            discountExist.DiscountUnit = model.DiscountUnit;
            discountExist.StartDate = model.StartDate;
            discountExist.EndDate = model.EndDate;
            discountExist.MinOrderValue = model.MinOrderValue;
            discountExist.MaxDiscountAmount = model.MaxDiscountAmount;
            try
            {
                var result = _discountServices.updateDiscount(discountExist);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Discount update failed! Please check Cateogry details and try again." });
            }

            return Ok(new Response { Status = "Success", Message = "Discount updated successfully!" });

        }



        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Route("Delete")]
        public IActionResult deleteDiscount(string discountId)
        {
            var discountExist = _discountServices.getDiscountById(discountId);
            if (discountExist == null)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Discount doesn't existed!" });
            try
            {
                _discountServices.deleteDiscount(discountId);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Discount delete failed! Please check Discount details and try again." });
            }

            return Ok(new Response { Status = "Success", Message = "Discount deleted successfully!" });
        }

        [Authorize]
        [HttpGet]
        [Route("AllDiscountApply")]
        public IActionResult getDiscountsCanApplytoCart(string cartId)
        {
            //get discounts that can apply to cart
            List<Discount> discounts = new List<Discount>();
            var cart = _billServices.GetBillById(cartId);
            if (cart == null || cart.Status != "CART" || cart.IsDelete)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "cart doesn't existed!" });
            }
            var cartItems = _billItemServices.getBillItems().Where(x => x.BillId == cart.BillId).ToList();
            List<string> productIds = new List<string>();
            foreach (var item in cartItems)
            {
                var productId = _productItemServices.GetProductItemById(item.ProductItemId).ProductId;
                productIds.Add(productId);
            }
            foreach (var item in productIds.Distinct())
            {
                var productdiscounts = _discountServices.getProductDiscountByProduct(item);
                foreach (var item1 in productdiscounts)
                {
                    discounts.Add(_discountServices.getDiscountById(item1.DiscountId));
                }
            }
            //
            List<DiscountResponse> View = new List<DiscountResponse>();
            foreach (var item in discounts)
            {
                View.Add(new DiscountResponse
                {
                    DiscountId = item.DiscountId,
                    DiscountDescription = item.DiscountDescription,
                    DiscountValue = item.DiscountValue,
                    DiscountUnit = item.DiscountUnit,
                    StartDate = item.StartDate,
                    EndDate = item.EndDate,
                    DiscountCode = item.DiscountCode,
                    MinOrderValue = item.MinOrderValue,
                    MaxDiscountAmount = item.MaxDiscountAmount,
                });
            }
            return Ok(View);
        }

    }
}
