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
    public class VariantController : ControllerBase
    {
        private readonly IVariantServices variantServices;
        private readonly IProductServices productServices;

        public VariantController(IProductServices productServices, IVariantServices variantServices)
        {
            this.productServices = productServices;
            this.variantServices = variantServices;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult GetVariant([FromQuery] string productId)
        {
            var result = new List<VariantRespone>();
            if (string.IsNullOrEmpty(productId))
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid input parameter please try again!" });
            }
            try
            {
                var product = productServices.getProductById(productId);
                if (product == null)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Product is not existed!, please try again!" });
                }
                var ls = variantServices.getVariants(productId).ToList();
                foreach (var variant in ls)
                {
                    result.Add(new VariantRespone
                    {
                        ProductId = variant.ProductId,
                        VariantId = variant.VariantId,
                        VariantName = variant.VariantName,
                        isDelete = variant.IsDelete,
                        Options = variant.VariantOptions.Select(op =>  new VariantOptionRespone()
                        {
                           VariantOptionId = op.VariantOptionId,
                           VariantId = op.VariantId,
                           Option = op.Option,
                           Status = op.Status,
                           isDelete = op.IsDelete
                        }).OrderBy(o => o.Option).ToList()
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
        public IActionResult CreateVariant([FromBody] InputVariantModel createVariant)
        {
            if (createVariant == null || createVariant.productId == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid input parameter please try again!" });
            }
            try
            {
                var pro = productServices.getProductById(createVariant.productId);
                if (pro == null)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Product is not existed!, please try again!" });
                }
                variantServices.addVariants(new Variant
                {
                    VariantId = Guid.NewGuid().ToString(),
                    ProductId = createVariant.productId,
                    VariantName = createVariant.VariantName
                });
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Variant creation failed! Please check Variant details and try again." });
            }

            return Ok(new Response { Status = "Success", Message = "Variant created successfully!" });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [Route("Update")]
        public IActionResult UpdateVariant([FromBody] InputVariantModel udpateVariant)
        {
            if (udpateVariant == null || udpateVariant.productId == null || udpateVariant.VariantId == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid input parameter, Please check again" });
            }

            try
            {
                var pro = productServices.getProductById(udpateVariant.productId);
                if (pro == null)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Product is not existed!, please try again!" });
                }
                variantServices.updateVariants(new Variant
                {
                    VariantId = udpateVariant.VariantId,
                    ProductId = udpateVariant.productId,
                    VariantName = udpateVariant.VariantName
                });
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Variant update failed! Please check Variant details and try again." });
            }

            return Ok(new Response { Status = "Success", Message = "Variant update successfully!" });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [Route("Delete")]
        public IActionResult DeleteVariant([FromBody] string variantId)
        {
            if (variantId == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid input information" });
            }

            try
            {
                variantServices.deleteVariants(variantId);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Variant delete failed! Please check Variant id and try again." });
            }

            return Ok(new Response { Status = "Success", Message = "Variant delete successfully!" });
        }
    }
}
