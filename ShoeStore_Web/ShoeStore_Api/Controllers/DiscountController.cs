using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.IActionResult.Categories;
using ShoeStore_Api.Services.Users;
using ShoeStore_Api.Models.Tables;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ShoeStore_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiscountController : ControllerBase
    {
        private readonly IDiscountServices _discountServices;
        public DiscountController(IDiscountServices discountServices)
        {
            _discountServices = discountServices;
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
                        DiscountId=item.DiscountId,
                        DiscountDescription=item.DiscountDescription,
                        DiscountValue=item.DiscountValue,
                        DiscountUnit=item.DiscountUnit,
                        StartDate=item.StartDate,
                        EndDate=item.EndDate,
                        DiscountCode=item.DiscountCode,
                        MinOrderValue=item.MinOrderValue,
                        MaxDiscountAmount=item.MaxDiscountAmount,
                    });
                }
                return Ok(discountView);
            }
            catch (Exception ex)
            {
                return BadRequest(new Response { Status="Error",Message="Error at get all address!Check again!"});
            }

        }



        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Route("Create")]
        public IActionResult createDiscount([FromBody] CreateDiscountModel model)
        {

            Discount discount = new Discount()
            {
                DiscountId=Guid.NewGuid().ToString(),
                DiscountDescription=model.DiscountDescription,
                DiscountValue=model.DiscountValue,
                StartDate=model.StartDate,
                EndDate=model.EndDate,
                DiscountUnit = model.DiscountUnit,
                DiscountCode=Guid.NewGuid().ToString("N").Substring(0,10),
                MinOrderValue=model.MinOrderValue,
                MaxDiscountAmount=model.MaxDiscountAmount,
                IsDelete=false
            };
            try
            {
                var result = _discountServices.AddDiscount(discount);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Discount creation failed! Please check Discount details and try again." });
            }

            return Ok(new Response { Status = "Success", Message = "Discount created successfully!" });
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
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Discount update failed! Please check Cateogry details and try again." });
            }

            return Ok(new Response { Status = "Success", Message = "Discount updated successfully!" });

        }



        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Route("Delete")]
        public IActionResult deleteDiscount(string dicountId)
        {
            var discountExist = _discountServices.getDiscountById(dicountId);
            if (discountExist == null)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Discount doesn't existed!" });
            try
            {
                _discountServices.deleteDiscount(dicountId);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Discount delete failed! Please check Discount details and try again." });
            }

            return Ok(new Response { Status = "Success", Message = "Discount deleted successfully!" });
        }
    }
}
