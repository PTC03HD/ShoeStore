using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShoeStore_Api.Models.Entity.Products;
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
    public class ProductController : ControllerBase
    {
        private readonly IProductServices productServices;

        private static int PageSizeDefault = 10;
        private static int PageNumberDefault = 1;
        public ProductController(IProductServices productServices, IVariantServices variantServices, IVariantOptionServices variantOptionServices)
        {
            this.productServices = productServices;
        }

        [HttpGet]
        public IActionResult getAll([FromQuery] FilterProductModel query)
        {
            var productResponeList = new List<ProductRespone>();
            try
            {
                query.PageNumber = query.PageNumber <= 0 ? PageNumberDefault : query.PageNumber;
                query.PageSize = query.PageSize <= 0 ? PageSizeDefault : query.PageSize;
                query.Keyword = string.IsNullOrEmpty(query.Keyword)?null:query.Keyword;

                if (!string.IsNullOrEmpty(query.productId?.Trim()))
                {
                    var findProduct = productServices.getProductById(query.productId) ?? throw new Exception();
                    productResponeList.Add(new ProductRespone
                    {
                        ProductId = query.productId,
                        ProductName = findProduct.ProductName,
                        ProductDescription = findProduct.ProductDescription,
                        ProductImages = findProduct.ProductImages,
                        Brand = new Models.IActionResult.Brand.BrandResponse { Id = findProduct.Brand.BrandId, Name = findProduct.Brand.BrandName },
                        Category = new Models.IActionResult.Categories.CategoryResponse() { Id = findProduct.Category.CategoryId, Name = findProduct.Category.CategoryName, ParentId = findProduct.Category.ParentId },
                        CreateDate = findProduct.CreateDate,
                        UpdateDate = findProduct.UpdateDate,
                        productPriceRange = GetPriceRange(findProduct.ProductItems)
                    });
                    return Ok(new ProductPaginationModel
                    {
                        Total = (int)Math.Ceiling((double)productServices.countProduct(query.Keyword, query.BrandName, query.CategoryName) / query.PageSize),
                        products = productResponeList
                    });
                }

                var result = productServices.getProducts(query.PageNumber, query.PageSize, query.Keyword, query.BrandName, query.CategoryName, query.sortOrder, query.minPrice, query.maxPrice).Where(p => !p.IsDelete).ToList();
                result.ForEach(p => productResponeList.Add(new ProductRespone
                {
                    ProductId = p.ProductId,
                    Brand = new Models.IActionResult.Brand.BrandResponse { Id = p.Brand.BrandId, Name = p.Brand.BrandName},
                    Category = new Models.IActionResult.Categories.CategoryResponse() { Id = p.Category.CategoryId, Name = p.Category.CategoryName, ParentId = p.Category.ParentId},
                    CreateDate = p.CreateDate,
                    ProductDescription = p.ProductDescription,
                    ProductImages = p.ProductImages,
                    ProductName = p.ProductName,
                    UpdateDate = p.UpdateDate,
                    productPriceRange = GetPriceRange(p.ProductItems)
                }));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Cannot get product list, please check condition!" });
            }
            return Ok(new ProductPaginationModel
            {
                Total = (int)Math.Ceiling((double)productServices.countProduct(query.Keyword, query.BrandName, query.CategoryName) / query.PageSize),
				products = productResponeList
			});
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
                    ProductDescription = createProduct.ProductDescription,
                    ProductImages = createProduct.ProductImages,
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
        [Route("Create/ProductVariants")]
        public IActionResult CreateProduct([FromBody] ProductVariantEntity createProductEntity)
        { 
            if (createProductEntity == null ||
                string.IsNullOrEmpty(createProductEntity.Product.ProductName) ||
                string.IsNullOrEmpty(createProductEntity.Product.ProductDescription))
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "createProductEntity is null" });
            }
            try
            {
                createProductEntity.Product.ProductId = Guid.NewGuid().ToString();
                createProductEntity.Variant.ToList().ForEach(v => v.VariantId = Guid.NewGuid().ToString());
                productServices.addProduct(createProductEntity);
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
                    ProductDescription = updateProduct.ProductDescription,
                    ProductImages = updateProduct.ProductImages,
                    Variants = updateProduct.Variants.Select(v => new Variant()
                    {
                        ProductId = v.productId,
                        VariantId = v.VariantId,
                        VariantName = v.VariantName,
                        IsDelete = v.IsDelete,
                        VariantOptions = v.Options.Select(o => new VariantOption()
                        {
                            VariantOptionId = o.VariantOptionId,
                            VariantId = o.variantId,
                            Option = o.Option,
                            Status = o.Status,
                            IsDelete = o.isDelete ?? false,
                        }).ToList()
                    }).ToList()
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

		private string GetPriceRange(ICollection<ProductItem> productItems)
		{
			if (productItems == null || !productItems.Any())
				return "Không có giá";

			var minPrice = productItems.Min(item => item.ProductPrice);
			var maxPrice = productItems.Max(item => item.ProductPrice);

			return $"{minPrice:N1}$ - {maxPrice:N1}$";
		}
	}
}
