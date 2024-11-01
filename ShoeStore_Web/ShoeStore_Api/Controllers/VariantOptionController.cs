using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.IActionResult.Products;
using ShoeStore_Api.Models.Tables;
using ShoeStore_Api.Services.Products;
using ShoeStore_Api.Services.VariantOptions;
using ShoeStore_Api.Services.Variants;

namespace ShoeStore_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VariantOptionController : ControllerBase
    {
        private readonly IVariantServices variantServices;
        private readonly IVariantOptionServices variantOptionServices;

        public VariantOptionController(IVariantOptionServices variantOptionServices, IVariantServices variantServices)
        {
            this.variantOptionServices = variantOptionServices;
            this.variantServices = variantServices;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult GetVariantOption([FromQuery] string variantId)
        {
            var result = new List<VariantOptionRespone>();
            if (string.IsNullOrEmpty(variantId))
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid input parameter please try again!" });
            }
            try
            {
                var product = variantServices.getVariantById(variantId);
                if (product == null)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Variant is not existed!, please try again!" });
                }
                var ls = variantOptionServices.getVariantOptionByVariantId(variantId).ToList();
                foreach (var variantOp in ls)
                {
                    result.Add(new VariantOptionRespone
                    {
                        VariantOptionId = variantOp.VariantOptionId,
                        VariantId = variantOp.VariantId,
                        Option = variantOp.Option,
                        Status = variantOp.Status
                    });
                }
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Cannot get variant list, please try again! " });
            }
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [Route("Create")]
        public IActionResult CreateVariantOption([FromBody] InputVariantOptionModel createVariantOption)
        {
            if (createVariantOption == null || string.IsNullOrEmpty(createVariantOption.variantId))
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid input parameter please try again!" });
            }
            try
            {
                var variant = variantServices.getVariantById(createVariantOption.variantId);
                if (variant == null)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "variant is not existed!, please try again!" });
                }
                variantOptionServices.addVariantOption(new VariantOption
                {
                    VariantOptionId = Guid.NewGuid().ToString(),
                    VariantId = createVariantOption.variantId,
                    Option = createVariantOption.Option,
                    Status = true
                });
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Variant option creation failed! Please check Variant Option details and try again." });
            }

            return Ok(new Response { Status = "Success", Message = "Variant Option created successfully!" });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [Route("Update")]
        public IActionResult UpdateVariant([FromBody] InputVariantOptionModel updateVariantOption)
        {
            if (updateVariantOption == null || updateVariantOption.variantId == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid input parameter, Please check again" });
            }

            try
            {
                var variant = variantServices.getVariantById(updateVariantOption.variantId);
                if (variant == null)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "variant is not existed!, please try again!" });
                }
                variantOptionServices.updateVariantOption(new VariantOption
                {
                    VariantOptionId = updateVariantOption.VariantOptionId,
                    VariantId = updateVariantOption.variantId,
                    Option = updateVariantOption.Option,
                    Status = updateVariantOption.Status
                });
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Variant option update failed! Please check Variant option details and try again." });
            }

            return Ok(new Response { Status = "Success", Message = "Variant option update successfully!" });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [Route("Delete")]
        public IActionResult DeleteVariant([FromBody] string variantOptionId)
        {
            if (variantOptionId == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "variant Option Id is null" });
            }

            try
            {
                variantOptionServices.deleteVariantOption(variantOptionId);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Variant option delete failed! Please check Variant option and try again." });
            }

            return Ok(new Response { Status = "Success", Message = "Variant option delete successfully!" });
        }
    }
}
