using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.IActionResult.Products;
using ShoeStore_Api.Models.Tables;
using ShoeStore_Api.Services.Products;
using ShoeStore_Api.Services.Users;

namespace ShoeStore_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductServices productServices;
        public ProductController(IProductServices productServices)
        {
            this.productServices = productServices;
        }

        [HttpGet]
        public void getAll()
        {

        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [Route("Create")]
        public IActionResult CreateProduct([FromBody] InputProductModel createProduct)
        {
            if (createProduct == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Product is null" });
            }
            try
            {
                productServices.addProduct(new Product()
                {
                    ProductId = Guid.NewGuid().ToString(),
                    CategoryId = createProduct.CategoryId,
                    BrandId = createProduct.BrandId,
                    ProductName = createProduct.ProductName,
                    ProductDescription = createProduct.ProductDescription
                });
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Product creation failed! Please check Product details and try again." });
            }

            return Ok(new Response { Status = "Success", Message = "Product created successfully!" });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [Route("Update")]
        public IActionResult UpdateProduct([FromBody] InputProductModel updateProduct)
        {
            if (updateProduct == null || updateProduct.ProductId == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Product or Product id is null" });
            }

            try
            {
                productServices.updateProduct(new Product
                {
                    ProductId = updateProduct.ProductId,
                    CategoryId = updateProduct.CategoryId,
                    BrandId = updateProduct.BrandId,
                    ProductName = updateProduct.ProductName,
                    ProductDescription = updateProduct.ProductDescription
                });
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Product update failed! Please check Product details and try again." });
            }

            return Ok(new Response { Status = "Success", Message = "Product update successfully!" });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [Route("Delete")]
        public IActionResult DeleteProduct([FromBody] string productId)
        {
            if (productId == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Product id is null" });
            }

            try
            {
                productServices.deleteProduct(productId);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Product delete failed! Please check Product id and try again." });
            }

            return Ok(new Response { Status = "Success", Message = "Product delete successfully!" });
        }
    }
}
