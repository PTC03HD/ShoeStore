using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ShoeStore_View.Services.Extensions;
using ShoeStore_Api.Models.Entity.Products;
using ShoeStore_Api.Models.IActionResult.Products;
using ShoeStore_View.Model.Request.CreateProduct;
using ShoeStore_View.Services.CallApi;
using System.Text.Json;
using ShoeStore_View.Services.File;

namespace ShoeStore_View.Pages.Admin.Manage.Products
{
    public class CreateProductModel : PageModel
    {
        private readonly IProductServices productServices;
        private readonly IBrandServices brandServices;
        private readonly ICategoryServices categoryServices;
        private readonly IWebHostEnvironment webHostEnvironment;

        public IList<SelectListItem> Brands { get; set; } = new List<SelectListItem>();
        public IList<SelectListItem> Categories { get; set; } = new List<SelectListItem>();

        public CreateProductModel(IBrandServices brandServices, ICategoryServices categoryServices, IProductServices productServices, IWebHostEnvironment webHostEnvironment)
        {
            this.brandServices = brandServices;
            this.categoryServices = categoryServices;
            this.productServices = productServices;
            this.webHostEnvironment = webHostEnvironment;
        }

        [BindProperty]
        public CreateProductVariantEntity CreateProductVariantInput { get; set; } = new CreateProductVariantEntity()
        {
            Product = new CreateProductEntity(),
            Variant = new List<CreateVariantEntity>(),
        };

        public async Task<IActionResult> OnGetAsync()
        {
            var brandResponse = await brandServices.getAllAsync();
            var categoryRespone = await categoryServices.getAllAsync();

            if (brandResponse != null && brandResponse.IsSuccessStatusCode)
            {
                Brands = brandResponse.Content.Select(b => new SelectListItem
                {
                    Value = b.Id,
                    Text = b.Name
                }).ToList();
            }
            if (categoryRespone != null && categoryRespone.IsSuccessStatusCode)
            {
                Categories = categoryRespone.Content.Select(c => new SelectListItem
                {
                    Value = c.Id,
                    Text = c.Name
                }).ToList();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return await OnGetAsync();
            }

            if (string.IsNullOrEmpty(CreateProductVariantInput.Product.BrandId) ||
               string.IsNullOrEmpty(CreateProductVariantInput.Product.CategoryId) ||
               string.IsNullOrEmpty(CreateProductVariantInput.Product.ProductName))
            {
                return await OnGetAsync();
            }

            var uploadImage = CreateProductVariantInput.Product.ProductImages;
            string[] allowedExtensions = new string[] { ".png", ".jpeg", ".jpg" };
            if (uploadImage == null || uploadImage.Length == 0)
            {
                return await OnGetAsync();
            }
            if (!uploadImage.IsFileExtensionAllowed(allowedExtensions))
            {
                return await OnGetAsync();
            }

            var uniqueFileName = FileServices.GetUniqueFileName(uploadImage.FileName);
            var uploads = Path.Combine(webHostEnvironment.WebRootPath, "data-images");
            var fullfilePath = Path.Combine(uploads, uniqueFileName);
            await uploadImage.CopyToAsync(new FileStream(fullfilePath, FileMode.Create));
            using (var fileStream = new FileStream(fullfilePath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                await uploadImage.CopyToAsync(fileStream);
            }
            var relativePath = fullfilePath.Substring(fullfilePath.IndexOf(@"\data-images"));

            var InsertProduct = new InputProductModel()
            {
                ProductName = CreateProductVariantInput.Product.ProductName,
                ProductDescription = CreateProductVariantInput.Product.ProductDescription,
                ProductImages = relativePath,
                BrandId = CreateProductVariantInput.Product.BrandId,
                CategoryId = CreateProductVariantInput.Product.CategoryId
            };
            if (CreateProductVariantInput.Variant?.Count == 0 || (CreateProductVariantInput.Variant?.Any(v => string.IsNullOrEmpty(v.Options)) ?? true))
            {
                var ProductRespone = await productServices.CreateProductAsync(InsertProduct);
                if (!ProductRespone.IsSuccessful)
                {
                    ModelState.AddModelError(string.Empty, ProductRespone.Error.ReasonPhrase);
                }
            }
            else
            {
                var variantListInsert = new List<InputVariantModel>();
                for (int iter = 0; iter <= CreateProductVariantInput.Variant.Count() - 1; iter++)
                {
                    var optionDictionary = JsonSerializer.Deserialize<List<Dictionary<string, string>>>(CreateProductVariantInput.Variant[iter].Options);
                    var optionList = optionDictionary
                                            .Where(o => o.ContainsKey("value"))
                                            .Select(o => o["value"])
                                            .ToList();
                    variantListInsert.Add(new InputVariantModel()
                    {
                        VariantName = CreateProductVariantInput.Variant[iter].VariantName,
                        Options = optionList.Select(op => new InputVariantOptionModel()
                        {
                            Option = op
                        }).ToList()
                    });
                }
                var productVariantInput = new ProductVariantEntity()
                {
                    Product = InsertProduct,
                    Variant = variantListInsert
                };
                var ProductRespone = await productServices.CreateProductWithVariantsAsync(productVariantInput);
                if (!ProductRespone.IsSuccessful)
                {
                    ModelState.AddModelError(string.Empty, ProductRespone.Error.Message);
                }
            }
            return await OnGetAsync();
        }
    }
}
