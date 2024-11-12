using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MimeKit.Encodings;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.IActionResult.Brand;
using ShoeStore_Api.Models.IActionResult.Categories;
using ShoeStore_Api.Models.Tables;
using ShoeStore_Api.Services.Brands;
using ShoeStore_Api.Services.Mail;
using ShoeStore_Api.Services.ProductItems;
using ShoeStore_Api.Services.Products;
using ShoeStore_Api.Services.Users;
using ShoeStore_Api.Services.VariantOptions;
using ShoeStore_Api.Services.Variants;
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
        private readonly IAddressServices _addressServices;
        private readonly IProductServices _productServices;
        private readonly IVariantServices _variantServices;
        private readonly IMailServices _emailService;

        public BillController(IBillServices billServices, IUserServices userServices, IBillItemServices billItemServices
            ,IProductItemServices productItemServices,IDiscountServices discountServices,IAddressServices addressServices,
            IProductServices productServices,IVariantServices variantServices,IMailServices mailServices)
        {
            _billServices = billServices;
            _userServices = userServices;
            _billItemServices = billItemServices;
            _productItemServices = productItemServices;
            _discountServices = discountServices;
            _addressServices = addressServices;
            _productServices = productServices;
            _variantServices = variantServices;
            _emailService = mailServices;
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
            var discount = _discountServices.getDiscountByCode(billExist.DiscountCode);
            if (billExist.DiscountCode != null)
            {
                if(discount.DiscountUnit=="PERCENT")
                billExist.TotalPrice = billExist.TotalPrice - (billExist.TotalPrice*discount.DiscountValue/100) + model.delivery;
                if(discount.DiscountUnit=="DOLA")
                billExist.TotalPrice = billExist.TotalPrice - discount.DiscountValue + model.delivery;
            }
            else
            {
                billExist.TotalPrice = billExist.TotalPrice + model.delivery;
            }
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
            var discount = new Discount();
            if(bill.DiscountCode != null)
            {
                discount = _discountServices.getDiscountByCode(bill.DiscountCode);
                discount.MaxDiscountAmount -= 1;
                _discountServices.updateDiscount(discount);
            }
            //update stock quantity
            var billItems = _billItemServices.getBillItems().Where(x=>x.BillId == bill.BillId).ToList();
            foreach (var item in billItems)
            {
                var productItem = _productItemServices.GetProductItemById(item.ProductItemId);
                productItem.StockQuantity -= item.OrderQuantity;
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
            if (model.Status != "SENDED" && model.Status != "CANCEL" && model.Status != "WAIT")
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid status" });
            }
            if(model.Status == "PAIDED")
            {
                bill.Paid = true;
            }
            else
            {
                bill.Status = model.Status;
            }
            try
            {
                _billServices.UpdateBill(bill);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Set status for this Bill failed! Please check details and try again." });
            }
            var user = _userServices.getUserById(bill.UserId);
            if (model.Status == "WAIT")
                _emailService.SendEmail(user.UserEmail, "Trạng thái đơn hàng", "Đơn hàng với giá tiền " + bill.TotalPrice + " đặt ngày " + bill.OrderDate + " đang được người bán hàng chuẩn bị!");
            if (model.Status == "SENDED")
                _emailService.SendEmail(user.UserEmail, "Trạng thái đơn hàng", "Đơn hàng với giá tiền " + bill.TotalPrice + " đặt ngày " + bill.OrderDate + " đã được người bán gửi đi");
            if (model.Status == "CANCEL")
                _emailService.SendEmail(user.UserEmail, "Trạng thái đơn hàng", "Đơn hàng với giá tiền " + bill.TotalPrice + " đặt ngày " + bill.OrderDate + " đã bị người bán hủy đơn ");
            return Ok(new Response { Status = "Success", Message = "Set Status successfully" });
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        [Route("All")]
        public IActionResult getAllBill()
        {
            try
            {
                var bills = _billServices.getBills().Where(x=>x.IsDelete==false && x.Status !="CART");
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
                        UserEmail = _userServices.getUserById(item.UserId).UserEmail,
                        Paid =item.Paid,
                        Status = item.Status,
                        DiscountCode = item.DiscountCode,
                        PaymentDate = item.PaymentDate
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
        public IActionResult getMyBills()
        {
            //get my bills
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var userLogin = _userServices.GetUserByEmail(email);
            
            try
            {
                var bills = _billServices.getBills().Where(x => x.IsDelete == false && x.UserId ==userLogin.UserId && x.Status != "CART");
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
                        UserEmail = userLogin.UserEmail,
                        Paid = item.Paid,
                        Status = item.Status,
                        DiscountCode = item.DiscountCode,
                        PaymentDate = item.PaymentDate
                    });
                }
                return Ok(billsView);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("Cancel")]
        public IActionResult cancelBill(string billId)
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var userLogin = _userServices.GetUserByEmail(email);
            var bill = _billServices.GetBillById(billId);
            if (!userLogin.IsAdmin)
            {
                if(bill.UserId != userLogin.UserId)
                {
                    return Unauthorized(new Response {Status="Unauthorized", Message="you don't have permission todo that"});
                }
            }
            if (bill == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid BillId" });
            }
            if(bill.Paid==true||bill.Status=="SENDED")
            {
                return BadRequest(new Response { Status = "Error", Message = "Cannot cancel this bill" });
            }
            bill.Status = "CANCEL";
            if (bill.DiscountCode != null)
            {
                var discount = _discountServices.getDiscountByCode(bill.DiscountCode);
                discount.MaxDiscountAmount += 1;
                _discountServices.updateDiscount(discount);
            }
            //update stock quantity
            var billItems = _billItemServices.getBillItems().Where(x => x.BillId == bill.BillId).ToList();
            foreach (var item in billItems)
            {
                var productItem = _productItemServices.GetProductItemById(item.ProductItemId);
                productItem.StockQuantity += item.OrderQuantity;
                try
                {
                    _productItemServices.UpdateProductItem(productItem);
                }
                catch (Exception ex)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "StockProductItem cannot update ! Please check details and try again." });
                }
            }
            try
            {
                _billServices.UpdateBill(bill);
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
            if (!userLogin.IsAdmin)
            {
                if (bill.UserId != userLogin.UserId)
                {
                    return Unauthorized(new Response { Status = "Unauthorized", Message = "you don't have permission todo that" });
                }
            }
            if (bill == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid BillId" });
            }
            var billItems= _billItemServices.getBillItems().Where(x=>x.BillId== billId && x.IsDelete==false);
            List<BillItemDetailResponse> billItemview = new List<BillItemDetailResponse>();
            foreach (var item in billItems)
            {
                var productItem = _productItemServices.GetProductItemById(item.ProductItemId);
                var variantOptions = _productItemServices.GetVariantOptionsByProductItemId(item.ProductItemId);
                Dictionary<string,string> variants = new Dictionary<string,string>();
                foreach (var item1 in variantOptions)
                {
                    var variant = _variantServices.getVariantById(item1.VariantId);
                    if(variant.IsDelete==false) 
                    variants.Add(variant.VariantName, item1.Option);
                }
                var billItemRes = new BillItemDetailResponse
                {
                    Name = _productServices.getProductById(productItem.ProductId).ProductName,
                    BillId = bill.BillId,
                    Img = productItem.VariantImg,
                    OrderQuantity = item.OrderQuantity,
                    Price = item.Price,
                    Variants = variants
                };
                billItemview.Add(billItemRes);
            }
            var address = _addressServices.getAddresses().Where(x => x.IsDefault == true).FirstOrDefault();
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
                UserEmail = userLogin.UserEmail,
                BillItems = billItemview,
                Address = new AddressResponse
                {
                    AddressId = address.AddressId,
                    PhoneNumber = address.PhoneNumber,
                    FullName = address.FullName,
                    Province = address.Province,
                    City = address.City,
                    District = address.District,
                    Ward = address.Ward,
                    Country = address.Country,
                    ZipCode = address.ZipCode,
                    UserId = address.UserId,
                    IsDefault = address.IsDefault,
                },
            };
            return Ok(billDetail);
        }

    }
}
