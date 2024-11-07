using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MimeKit.Encodings;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.IActionResult.Brand;
using ShoeStore_Api.Models.IActionResult.Categories;
using ShoeStore_Api.Models.Tables;
using ShoeStore_Api.Services.Brands;
using ShoeStore_Api.Services.ProductItems;
using ShoeStore_Api.Services.Users;
using System.Net.NetworkInformation;
using System.Security.Claims;

namespace ShoeStore_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BillController : ControllerBase
    {
        private readonly IBillItemServices _billItemServices;
        private readonly IUserServices _userServices;
        private readonly IBillServices _billServices;
        private readonly IProductItemServices _productItemServices;
        private readonly IDiscountServices _discountServices;
        public BillController(IBillServices billServices, IUserServices userServices, IBillItemServices billItemServices,IProductItemServices productItemServices,IDiscountServices discountServices)
        {
            _billServices = billServices;
            _userServices = userServices;
            _billItemServices = billItemServices;
            _productItemServices = productItemServices;
            _discountServices = discountServices;
        }


        [Authorize]
        [HttpPost]
        [Route("Create")]
        public IActionResult createBill([FromBody] CreateBillModel model)
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var userLogin = _userServices.GetUserByEmail(email);
            //check user have cart
            Bill billExist = _billServices.GetBillByUserId(userLogin.UserId);
            if (billExist == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Cart doen't exist" });
            }
            billExist.OrderDate = DateTime.Now;
            billExist.PaymentMethod = model.PaymentMethod;
            billExist.ShippingMethod = model.ShippingMethod;
            billExist.Status = "BILL";
            billExist.Paid = false;
            try
            {
                _billServices.UpdateBill(billExist);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Bill creation failed! Please check Bill details and try again." });
            }
            return Ok(new Response { Status = "Success", Message = "Create bill successfully!" });
        }

        [Authorize]
        [HttpPost]
        [Route("Payment")]
        public IActionResult payment([FromBody] PaymentModel model)
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var userLogin = _userServices.GetUserByEmail(email);
            var bill = _billServices.GetBillById(model.BillId);
            if(bill == null || bill.UserId != userLogin.UserId)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid BillId"});
            }
            bill.Paid = true;
            bill.PaymentDate = DateTime.Now;
            bill.Status = "WAIT";//wait for shop send product
            var discount = _discountServices.getDiscountByCode(bill.DiscountCode);
            discount.MaxDiscountAmount -= 1;
            //update stock quantity
            var billItems = _billItemServices.getBillItems().Where(x=>x.BillId == bill.BillId).ToList();
            foreach (var item in billItems)
            {
                var productItem = _productItemServices.GetProductItemById(item.ProductItemId);
                productItem.StockQuantity -= 1;
                try
                {
                    _productItemServices.UpdateProductItem(productItem);
                }catch (Exception ex)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "StockProductItem cannot update ! Please check details and try again." });
                }
            }
            try
            {
                _billServices.UpdateBill(bill);
                _discountServices.updateDiscount(discount);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Payment for this Bill failed! Please check details and try again." });
            }
            return Ok(new Response { Status = "Success", Message = "Pay for this bill successfully!" });
        }

        [Authorize(Roles ="Admin")]
        [HttpPost]
        [Route("SetStatus")]
        public IActionResult setStatus([FromBody] SetStatusModel model)
        {
            var bill = _billServices.GetBillById(model.BillId);
            if (bill == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid BillId" });
            }
            if (model.Status != "SENDED" && model.Status != "DONE" && model.Status != "WAIT")
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid status" });
            }
            bill.Status = model.Status;
            try
            {
                _billServices.UpdateBill(bill);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Set status for this Bill failed! Please check details and try again." });
            }
            return Ok(new Response { Status = "Success", Message = "Set Status successfully" });
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        [Route("All")]
        public IActionResult getAllBill(string status)
        {
            if (status != "SENDED" && status != "DONE" && status!= "WAIT" && status!= "BILL")
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid status" });
            }
            try
            {
                var bills = _billServices.getBills().Where(x=>x.IsDelete==false && x.Status ==status);
                List<BillResponse> billsView = new List<BillResponse>();
                foreach (var item in bills)
                {
                    
                    billsView.Add(new BillResponse
                    {
                        BillId = item.BillId,
                        OrderDate = item.OrderDate,
                        PaymentMethod = item.PaymentMethod,
                        ShippingMethod = item.ShippingMethod,
                        TotalPrice = item.TotalPrice,
                        UserId = item.UserId,
                        Paid =item.Paid,
                    });
                }
                return Ok(billsView);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "User")]
        [HttpGet]
        [Route("MyBills")]
        public IActionResult getMyBills(string status)
        {
            //get my bills
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var userLogin = _userServices.GetUserByEmail(email);
            if (status != "SENDED" && status != "DONE" && status != "WAIT" && status != "BILL")
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid status" });
            }
            try
            {
                var bills = _billServices.getBills().Where(x => x.IsDelete == false && x.Status == status && x.UserId ==userLogin.UserId);
                List<BillResponse> billsView = new List<BillResponse>();
                foreach (var item in bills)
                {
                    billsView.Add(new BillResponse
                    {
                        BillId = item.BillId,
                        OrderDate = item.OrderDate,
                        PaymentMethod = item.PaymentMethod,
                        ShippingMethod = item.ShippingMethod,
                        TotalPrice = item.TotalPrice,
                        UserId = item.UserId,
                        Paid = item.Paid,
                    });
                }
                return Ok(billsView);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "User")]
        [HttpPost]
        [Route("Cancel")]
        public IActionResult cancelBill(string billId)
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var userLogin = _userServices.GetUserByEmail(email);
            var bill = _billServices.GetBillById(billId);
            if (bill == null || bill.UserId != userLogin.UserId)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid BillId" });
            }
            if(bill.Paid==true)
            {
                return BadRequest(new Response { Status = "Error", Message = "Cannot cancel this bill" });
            }
            var discount = _discountServices.getDiscountByCode(bill.DiscountCode);
            discount.MaxDiscountAmount += 1;
            try
            {
                _discountServices.updateDiscount(discount);
                _billServices.DeleteBill(billId);
            }catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Delete Bill faild !CHeck and Try Again" });
            }
            return Ok(new Response { Status = "Success", Message = "Cancel bill successfully" });
        }

        [Authorize]
        [HttpGet]
        [Route("Detail")]
        public IActionResult getBillDetail(string billId)
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var userLogin = _userServices.GetUserByEmail(email);
            var bill = _billServices.GetBillById(billId);
            if (bill == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid BillId" });
            }
            var billItems= _billItemServices.getBillItems().Where(x=>x.BillId== billId && x.IsDelete==false);
            List<BillItemResponse> billItemview = new List<BillItemResponse>();
            foreach (var item in billItems)
            {
                var billItemRes = new BillItemResponse
                {
                    BillItemId = item.BillItemId,
                    BillId = item.BillId,
                    ProductItemId = item.ProductItemId,
                    ProductItem = _productItemServices.GetProductItemById(item.ProductItemId),
                    OrderQuantity = item.OrderQuantity,
                    Price = item.Price,
                };
                billItemview.Add(billItemRes);
            }
            BillDetailResponse billDetail =new BillDetailResponse()
            {
                BillId = billId,
                DiscountCode = bill.DiscountCode,
                OrderDate = bill.OrderDate,
                PaymentDate = bill.PaymentDate,
                Paid = bill.Paid,
                PaymentMethod = bill.PaymentMethod,
                ShippingMethod = bill.ShippingMethod,
                Status = bill.Status,
                TotalPrice = bill.TotalPrice,
                UserId = bill.UserId,
                BillItems = billItemview
            };
            return Ok(billDetail);
        }

    }
}
