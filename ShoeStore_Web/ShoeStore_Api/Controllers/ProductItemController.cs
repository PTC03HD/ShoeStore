using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.IActionResult.ProductItems;
using ShoeStore_Api.Models.IActionResult.Products;
using ShoeStore_Api.Models.Tables;
using ShoeStore_Api.Services.ProductItems;
using ShoeStore_Api.Services.Products;
using ShoeStore_Api.Services.VariantOptions;
using System.Runtime.CompilerServices;

namespace ShoeStore_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductItemController : ControllerBase
    {
        private readonly IProductItemServices productItemServices;
        private readonly IProductServices productServices;
        private readonly IVariantOptionServices variantOptionServices;

        private static int PageSizeDefault = 10;
        private static int PageNumberDefault = 1;

        public ProductItemController(IProductItemServices productItemServices, IProductServices productServices, IVariantOptionServices variantOptionServices)
        {
            this.productItemServices = productItemServices;
            this.productServices = productServices;
            this.variantOptionServices = variantOptionServices;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [Route("Create")]
        public IActionResult CreateProductItem([FromBody] InputProductItemModel inputProductItemCreate)
        {
            if (inputProductItemCreate == null || string.IsNullOrEmpty(inputProductItemCreate.ProductId) || inputProductItemCreate.variantOptionIds == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid input parameter please try again!" });
            }
            try
            {
                productItemServices.AddProductItem(new ProductItem
                {
                    ProductItemId = Guid.NewGuid().ToString(),
                    ProductId = inputProductItemCreate.ProductId,
                    Sku = inputProductItemCreate.Sku??"",
                    StockQuantity = inputProductItemCreate.StockQuantity??0,
                    VariantImg = inputProductItemCreate.VariantImg??"",
                    ProductPrice = inputProductItemCreate.ProductPrice
                }, inputProductItemCreate.variantOptionIds);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Product item creation failed! Please check Product item details and try again." });
            }

            return Ok(new Response { Status = "Success", Message = "Product item created successfully!" });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [Route("Update")]
        public IActionResult UpdateProductItem([FromBody] UpdateProductItemModel updateProductItemCreate)
        {
            if (updateProductItemCreate == null || 
                string.IsNullOrEmpty(updateProductItemCreate.ProductId) || 
                updateProductItemCreate.ProductItemId == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid input parameter please try again!" });
            }
            try
            {
                productItemServices.UpdateProductItem(new ProductItem
                {
                    ProductItemId = updateProductItemCreate.ProductItemId,
                    ProductId = updateProductItemCreate.ProductId,
                    Sku = updateProductItemCreate.Sku ?? "",
                    StockQuantity = updateProductItemCreate.StockQuantity ?? 0,
                    VariantImg = updateProductItemCreate.VariantImg ?? "",
                    ProductPrice = updateProductItemCreate.ProductPrice
                });
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Product item update failed! Please check Product item details and try again." });
            }

            return Ok(new Response { Status = "Success", Message = "Product item updated successfully!" });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [Route("Delete")]
        public IActionResult DeleteProductItem([FromBody] string productItemId)
        {
            if (productItemId == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid input parameter please try again!" });
            }
            try
            {
                productItemServices.DeleteProductItem(productItemId);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Product item update failed! Please check Product item details and try again." });
            }

            return Ok(new Response { Status = "Success", Message = "Product item updated successfully!" });
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult GetProductItem([FromQuery] FilterProductItemModel query)
        {
            query.PageNumber = query.PageNumber <= 0 ? PageNumberDefault : query.PageNumber;
            query.PageSize = query.PageSize <= 0 ? PageSizeDefault : query.PageSize;

            var result = new List<ProductItemRespone>();
            productItemServices.GetProductItems(query.PageNumber, query.PageSize, string.IsNullOrEmpty(query.productId) ? "" : query.productId).ToList().ForEach(p => result.Add(new ProductItemRespone
            {
                ProductId = p.ProductId,
                ProductItemId = p.ProductItemId,
                ProductPrice = p.ProductPrice,
                Sku = p.Sku,
                StockQuantity = p.StockQuantity,
                VariantImg = p.VariantImg,
                isDelete = p.IsDelete,
            }));
            var a = productItemServices.countProductItem(query.productId ?? "");
            return Ok(new ProductItemPaginationModel()
            {
                Total = (int)Math.Ceiling((double)productItemServices.countProductItem(query.productId ?? "") / query.PageSize),
                ProductItems = result,
            });
        }
    }
}
