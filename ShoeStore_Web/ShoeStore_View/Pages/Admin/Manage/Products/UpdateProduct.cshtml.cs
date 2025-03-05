using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using ShoeStore_Api.Models.IActionResult.ProductItems;
using ShoeStore_Api.Models.IActionResult.Products;
using ShoeStore_View.Model.Request.ManageProduct;
using ShoeStore_View.Services.CallApi;
using ShoeStore_View.Services.Extensions;
using ShoeStore_View.Services.File;

namespace ShoeStore_View.Pages.Admin.Manage.Products
{
    public class UpdateProductModel : PageModel
    {
        private readonly IProductServices productServices;
        private readonly IProductItemServices productItemServices;
        private readonly IBrandServices brandServices;
        private readonly ICategoryServices categoryServices;
        private readonly IVariantServices variantServices;
        private readonly IVariantOptionServices variantOptionServices;
        private readonly IWebHostEnvironment webHostEnvironment;

        public IList<SelectListItem> Brands { get; set; } = new List<SelectListItem>();
        public IList<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
        public ProItemPagination Input { get; set; } = new ProItemPagination();
        public UpdateProductModel(IProductServices productServices,
                                IBrandServices brandServices,
                                ICategoryServices categoryServices,
                                IVariantServices variantServices,
                                IProductItemServices productItemServices,
                                IVariantOptionServices variantOptionServices,
                                IWebHostEnvironment webHostEnvironment)
        {
            this.productServices = productServices;
            this.brandServices = brandServices;
            this.categoryServices = categoryServices;
            this.variantServices = variantServices;
            this.productItemServices = productItemServices;
            this.variantOptionServices = variantOptionServices;
            this.webHostEnvironment = webHostEnvironment;
        }

        [BindProperty]
        public UpdateProductEntity updateProduct { get; set; }
        [BindProperty]
        public IList<VariantRespone> updateVariant { get; set; }
        [BindProperty]
        public IList<ProductItemRespone> updateProductItems { get; set; } = new List<ProductItemRespone>();
        public IList<ProductItemRespone> fullProductItems { get; set; } = new List<ProductItemRespone>();
        public class ProItemPagination
        {
            public string ProductId { get; set; } = "";
            public IList<ProductItemRespone> updateProductItems { get; set; } = new List<ProductItemRespone>();
            public int pageNumber { get; set; } = 1;
            public int pageCount { get; set; }
            public int pageSize { get; set; } = 6;
        }
        public async Task<IActionResult> OnGetAsync(string ProductId)
        {
            if (string.IsNullOrWhiteSpace(ProductId) || !Guid.TryParse(ProductId, out Guid result))
            {
                return Redirect("/Admin/Products");
            }
            await GetUpdateProductInforAsync(ProductId);
            return Page();
        }

        public async Task<IActionResult> OnGetProductItemAsync(string ProductId, int? pageNum, int? pageSize)
        {
            await GetProductItemsAsync(ProductId, pageNum, pageSize);
            return Partial("_ProductItemListPartial", Input);
        }

        public async Task<IActionResult> OnGetEditRowAsync(string ProductId, string Sku, int? pageNumber, int? pageSize)
        {
            if (string.IsNullOrWhiteSpace(Sku))
            {
                return await OnGetAsync(ProductId);
            }
            await GetProductItemsAsync(ProductId, pageNumber, pageSize);
            var item = updateProductItems.Where(i => i.Sku == Sku).FirstOrDefault();
            if (item == null)
            {
                return await OnGetAsync(Input.ProductId);
            }
            return Partial("_EditRowPartial", item);
        }

        public async Task<IActionResult> OnGetCancelEditAsync(string ProductId, string Sku, int? pageNumber, int? pageSize)
        {
            if (string.IsNullOrWhiteSpace(Sku))
            {
                return await OnGetAsync(ProductId);
            }
            await GetProductItemsAsync(ProductId, pageNumber, pageSize);
            var item = updateProductItems.Where(i => i.Sku == Sku).FirstOrDefault();
            if (item == null)
            {
                return await OnGetAsync(ProductId);
            }
            return Partial("_RowPartial", item);
        }

        public async Task<IActionResult> OnPostUpdateProductAsync()
        {
            var uploadImage = updateProduct.ProductImages;
            string[] allowedExtensions = new string[] { ".png", ".jpeg", ".jpg" };
            if (uploadImage != null && (!uploadImage.IsFileExtensionAllowed(allowedExtensions) || uploadImage.Length == 0))
            {
                return await OnGetAsync(updateProduct.ProductId);
            }
            var updateVariant = JsonConvert.DeserializeObject<List<VariantRespone>>(
                HttpContext.Session.GetString("PreVariant") ?? "[]"
            );
            var preImage = HttpContext.Session.GetString("PreImage") ?? "";
            fullProductItems = JsonConvert.DeserializeObject<List<ProductItemRespone>>(
                HttpContext.Session.GetString("PreItems") ?? "[]"
            ) ?? fullProductItems;

            //update Product
            updateProduct.Variants = updateVariant.Select(v => new InputVariantModel()
            {
                VariantId = v.VariantId,
                VariantName = v.VariantName,
                Options = v.Options.Select(o => new InputVariantOptionModel()
                {
                    VariantOptionId = o.VariantOptionId,
                    Option = o.Option,
                    Status = o.Status,
                    variantId = o.VariantId,
                    isDelete = o.isDelete
                }).ToList(),
                productId = v.ProductId,
                IsDelete = v.isDelete ?? false,
            }).ToList();

            updateProduct.ProductItems = fullProductItems.Select(i => new InputProductItemModel()
            {
                ProductItemId = i.ProductItemId,
                ProductId = i.ProductId,
                isDelete = i.isDelete ?? false,
                ProductPrice = i.ProductPrice,
                Sku = i.Sku,
                StockQuantity = i.StockQuantity,
                VariantImg = i.VariantImg
            }).ToList();
            var relativePath = "";
            if (uploadImage != null && !preImage.Equals(uploadImage?.FileName))
            {
                var uniqueFileName = FileServices.GetUniqueFileName(uploadImage.FileName);
                var uploads = Path.Combine(webHostEnvironment.WebRootPath, "data-images");
                var fullfilePath = Path.Combine(uploads, uniqueFileName);
                using (var fileStream = new FileStream(fullfilePath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    await uploadImage.CopyToAsync(fileStream);
                }
                relativePath = fullfilePath.Substring(fullfilePath.IndexOf(@"data-images"));
            }

            var productRespone = await productServices.UpdateProductAsync(new InputProductModel()
            {
                ProductId = updateProduct.ProductId,
                BrandId = updateProduct.BrandId,
                CategoryId = updateProduct.CategoryId,
                ProductDescription = updateProduct.ProductDescription,
                ProductItems = updateProduct.ProductItems,
                ProductName = updateProduct.ProductName,
                Variants = updateProduct.Variants,
                ProductImages = relativePath.Count() > 0 ? relativePath : preImage,
            });

            //Update
            return await OnGetAsync(updateProduct.ProductId);
        }

        public async Task<IActionResult> OnPostAsync(string ProductId, string Action)
        {
            if (string.IsNullOrWhiteSpace(ProductId) || !Guid.TryParse(ProductId, out Guid result))
            {
                return Redirect("/Admin/Products");
            }
            if (Action == "Update")
            {
                await GetUpdateProductInforAsync(ProductId);
                ModelState.Clear();
            }
            return await OnGetAsync(ProductId);
        }
        public async Task<IActionResult> OnPostUpdateRowAsync(UpdateProductItemModel updateProItem, string Action, int? pageNumber, int? pageSize)
        {
            if (string.IsNullOrWhiteSpace(updateProItem.ProductId) || !Guid.TryParse(updateProItem.ProductId, out Guid result))
            {
                return Redirect("/Admin/Products");
            }
            await GetProductItemsAsync(updateProItem.ProductId, pageNumber, pageSize);
            var item = updateProductItems.Where(i => i.Sku == updateProItem.Sku).FirstOrDefault();
            if (Action == "UpdateProductItem")
            {
                if (item == null || (item.StockQuantity.Equals(updateProItem.StockQuantity) && item.ProductPrice.Equals(updateProItem.ProductPrice) && (item.VariantImg ?? "").Equals(updateProItem.VariantImg ?? "")))
                {
                    return Partial("_EditRowPartial", item);
                }
                item.ProductPrice = updateProItem.ProductPrice;
                item.StockQuantity = updateProItem.StockQuantity;
                item.VariantImg = updateProItem.VariantImg;
                var updateItem = fullProductItems.Where(i => i.Sku == item.Sku && (!i.isDelete ?? true)).FirstOrDefault();
                if (updateItem != null) updateItem = item;
            }
            else
            {
                return Partial("_EditRowPartial", item);
            }
            HttpContext.Session.SetString("PreVariant", JsonConvert.SerializeObject(updateVariant));
            HttpContext.Session.SetString("PreItems", JsonConvert.SerializeObject(fullProductItems));
            return Partial("_RowPartial", item);
        }

        public async Task<IActionResult> OnPostAddNewVariantAsync(string ProductId, string VariantId, string variantIndex)
        {
            if (string.IsNullOrEmpty(ProductId) || string.IsNullOrEmpty(VariantId))
            {
                return Partial("_ProductItemListPartial", Input);
            }
            bool check = int.TryParse(variantIndex, out var index);
            if (!check)
            {
                return await OnGetAsync(ProductId);
            }

            var updateVariant = JsonConvert.DeserializeObject<List<VariantRespone>>(
                HttpContext.Session.GetString("PreVariant") ?? "[]"
            );

            fullProductItems = JsonConvert.DeserializeObject<List<ProductItemRespone>>(
                HttpContext.Session.GetString("PreItems") ?? "[]"
            ) ?? fullProductItems;

            var variantCount = HttpContext.Session.GetInt32("VariantCount");

            //Create new Variant
            if (index < variantCount)
            {
                updateVariant[index].isDelete = false;
                updateVariant[index].VariantName = "";
            }
            else
            {
                updateVariant.Add(new VariantRespone()
                {
                    ProductId = ProductId,
                    isDelete = false,
                    VariantId = VariantId,
                    VariantName = "",
                    Options = new List<VariantOptionRespone>(),
                });
            }

            // Serialize và lưu danh sách vào Session
            HttpContext.Session.SetString("PreVariant", JsonConvert.SerializeObject(updateVariant));
            HttpContext.Session.SetString("PreItems", JsonConvert.SerializeObject(fullProductItems));

            await GetProductItemsAsync(ProductId, null, null);
            return Partial("_ProductItemListPartial", Input);
        }

        public async Task<IActionResult> OnPostUpdateVariantNameAsync(string ProductId, string variantIndex, string VariantName)
        {
            if (string.IsNullOrEmpty(ProductId) || string.IsNullOrEmpty(variantIndex) || string.IsNullOrEmpty(VariantName))
            {
                return Partial("_ProductItemListPartial", Input);
            }
            bool check = int.TryParse(variantIndex, out var index);
            if (!check)
            {
                return Partial("_ProductItemListPartial", Input);
            }
            // Lấy danh sách từ Session
            var updateVariant = JsonConvert.DeserializeObject<List<VariantRespone>>(
                HttpContext.Session.GetString("PreVariant") ?? "[]"
            );

            fullProductItems = JsonConvert.DeserializeObject<List<ProductItemRespone>>(
                HttpContext.Session.GetString("PreItems") ?? "[]"
            ) ?? fullProductItems;


            if (index < updateVariant.Count() && !updateVariant[index].VariantName.Equals(VariantName.Trim().ToLower()))
            {
                updateVariant[index].VariantName = VariantName.Trim().ToLower();
            }

            HttpContext.Session.SetString("PreVariant", JsonConvert.SerializeObject(updateVariant));
            HttpContext.Session.SetString("PreItems", JsonConvert.SerializeObject(fullProductItems));
            await GetProductItemsAsync(ProductId, null, null);
            return Partial("_ProductItemListPartial", Input);
        }

        public async Task<IActionResult> OnPostUpdateVariantOptionAsync(string ProductId, string variantIndex, string Tags)
        {
            bool check = int.TryParse(variantIndex, out var index);
            if (!check)
            {
                return await OnGetAsync(ProductId);
            }
            // Lấy dữ liệu từ Session và deserialize
            var updateVariant = JsonConvert.DeserializeObject<List<VariantRespone>>(
                HttpContext.Session.GetString("PreVariant") ?? "[]"
            );
            var optionsCount = JsonConvert.DeserializeObject<List<int>>(
                HttpContext.Session.GetString("OptionCount") ?? "[]"
            );
            var itemCount = HttpContext.Session.GetInt32("ItemCount");
            var variantCount = HttpContext.Session.GetInt32("VariantCount");

            fullProductItems = JsonConvert.DeserializeObject<List<ProductItemRespone>>(
                HttpContext.Session.GetString("PreItems") ?? "[]"
            ) ?? fullProductItems;

            //update Variant Option
            var currentVariantOptions = updateVariant[index].Options;
            var changeVariantOptions = string.IsNullOrWhiteSpace(Tags) ? new List<string>() : new List<string>(Tags.Split(','));
            List<string> diffOption;
            if (currentVariantOptions.Count() >= changeVariantOptions.Count)
            {
                diffOption = currentVariantOptions.Select(vo => vo.Option ?? "").Except(changeVariantOptions).ToList();
            }
            else
            {
                diffOption = changeVariantOptions.Except(currentVariantOptions.Where(o => o.isDelete == false).Select(vo => vo.Option ?? "").ToList()).ToList();
            }

            for (int i = 0; i < Math.Max(currentVariantOptions.Count, changeVariantOptions.Count); i++)
            {
                if (i < currentVariantOptions.Count && i < changeVariantOptions.Count)
                {
                    var updateItems = fullProductItems.Where(item => item.Sku?.Contains(currentVariantOptions[i].Option ?? "") ?? false).ToList();
                    updateItems.ForEach(item => item.Sku?.Replace(currentVariantOptions[i].Option ?? "", changeVariantOptions[i]));
                    currentVariantOptions[i].Option = changeVariantOptions[i];
                    currentVariantOptions[i].isDelete = false;
                }
                else if (i < currentVariantOptions.Count)
                {
                    var removeList = fullProductItems.ToList();
                    removeList.RemoveAll(item => item.Sku?.Contains(diffOption.FirstOrDefault() ?? "") ?? false);
                    fullProductItems = removeList;
                    if (index <= optionsCount.Count() && i < optionsCount[index])
                    {
                        currentVariantOptions[i].Option = diffOption.FirstOrDefault();
                        currentVariantOptions[i].isDelete = true;
                    }
                    else
                    {
                        currentVariantOptions.RemoveAt(i);
                        i--;
                    }
                    if (diffOption.Count != 0) diffOption.RemoveAt(0);
                }
                else
                {
                    currentVariantOptions.Add(new VariantOptionRespone()
                    {
                        VariantOptionId = Guid.NewGuid().ToString(),
                        VariantId = updateVariant[index].VariantId,
                        Option = changeVariantOptions[i],
                        Status = true,
                        isDelete = false
                    });

                }
            }

            //remove variant index
            if (changeVariantOptions.Count == 0)
            {
                if (index < variantCount)
                {
                    updateVariant[index].isDelete = true;
                    updateVariant[index].Options.ToList().ForEach(o => o.isDelete = true);
                }
                else
                {
                    updateVariant.RemoveAt(index);
                }
            }

            //Calculate new Product Item Matrix
            var optionMatrix = updateVariant.Where(o => o.isDelete == false).Select(iv => iv.Options.Where(o => o.isDelete == false).Select(o => o.Option).ToList()).ToList();
            var insertCombination = getAllCombination(optionMatrix);
            insertCombination = insertCombination.Count == 1 && insertCombination[0].Count == 0 ? new List<List<string>>() : insertCombination;
            for (int i = 0; i < Math.Max(insertCombination.Count, fullProductItems.Count); i++)
            {
                if (i < fullProductItems.Count && i < insertCombination.Count)
                {
                    fullProductItems[i].ProductPrice = 0;
                    fullProductItems[i].StockQuantity = 0;
                    fullProductItems[i].Sku = string.Join("-", insertCombination[i].Select(o => o.Trim().ToLower()));
                    fullProductItems[i].isDelete = false;
                }
                else if (i < fullProductItems.Count)
                {
                    if (i < itemCount)
                    {
                        fullProductItems[i].isDelete = true;
                    }
                    else
                    {
                        fullProductItems.RemoveAt(i);
                        i--;
                    }
                }
                else
                {
                    fullProductItems.Add(new ProductItemRespone()
                    {
                        ProductId = ProductId,
                        ProductItemId = Guid.NewGuid().ToString(),
                        ProductPrice = 0,
                        StockQuantity = 0,
                        Sku = string.Join("-", insertCombination[i].Select(o => o.Trim().ToLower())),
                        isDelete = false
                    });
                }
            }
            HttpContext.Session.SetString("PreVariant", JsonConvert.SerializeObject(updateVariant));
            HttpContext.Session.SetString("PreItems", JsonConvert.SerializeObject(fullProductItems));
            await GetProductItemsAsync(ProductId, null, null);
            return Partial("_ProductItemListPartial", Input);
        }
        public async Task GetProductItemsAsync(string ProductId, int? pageNum, int? pageSize)
        {
            var updateVariant = JsonConvert.DeserializeObject<List<VariantRespone>>(
                HttpContext.Session.GetString("PreVariant") ?? "[]"
            );

            fullProductItems = JsonConvert.DeserializeObject<List<ProductItemRespone>>(
                HttpContext.Session.GetString("PreItems") ?? "[]"
            ) ?? fullProductItems;

            Input.pageNumber = pageNum ?? Input.pageNumber;
            Input.pageSize = pageSize ?? Input.pageSize;
            var content = fullProductItems.Skip((Input.pageNumber - 1) * Input.pageSize).Take(Input.pageSize).ToList();

            Input.pageCount = (int)Math.Ceiling((double)fullProductItems.Where(pi => !pi.isDelete ?? false).ToList().Count / Input.pageSize);
            updateProductItems = content ?? new List<ProductItemRespone>();
            Input.updateProductItems = updateProductItems;
            Input.ProductId = ProductId;
        }

        public async Task GetUpdateProductInforAsync(string ProductId)
        {
            var productRespone = await productServices.getAllAsync(new FilterProductModel()
            {
                productId = ProductId
            });
            var variantRespone = await variantServices.getVariantByProductIdAsync(ProductId);
            var brandResponse = await brandServices.getAllAsync();
            var categoryRespone = await categoryServices.getAllAsync();
            var fullproductItemRespone = await productItemServices.getProductItemAsync(new FilterProductItemModel()
            {
                PageNumber = 1,
                PageSize = int.MaxValue,
                productId = ProductId
            });
            if (productRespone != null && productRespone.IsSuccessful)
            {
                var updatePro = productRespone.Content.products.FirstOrDefault();
                var fullPath = webHostEnvironment.WebRootPath + "\\" + updatePro?.ProductImages;
                updateProduct = new UpdateProductEntity()
                {
                    ProductId = updatePro.ProductId,
                    BrandId = updatePro.Brand.Id,
                    CategoryId = updatePro.Category.Id,
                    ProductName = updatePro.ProductName,
                    ProductDescription = updatePro.ProductDescription,
                    ProductImages = FileServices.ConvertToIFormFile(fullPath)
                };
            }
            if (variantRespone != null && variantRespone.IsSuccessful)
            {
                //remove deleted result
                updateVariant = variantRespone.Content;
                var resultVariant = variantRespone.Content.Where(v => !v.isDelete ?? false).ToList();
                resultVariant = resultVariant
                                    .Select(v =>
                                    {
                                        v.Options = v.Options;
                                        return v;
                                    })
                                    .ToList();
                updateVariant = resultVariant;
            }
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
            if (fullproductItemRespone != null && fullproductItemRespone.IsSuccessful)
            {
                fullProductItems = fullproductItemRespone.Content.ProductItems.ToList();
                Input.updateProductItems = fullProductItems;
                Input.ProductId = ProductId;
            }

            var optionCountList = updateVariant.Select(v => v.Options.Count).ToList();
            var variantCount = updateVariant.Count;
            HttpContext.Session.SetString("OptionCount", JsonConvert.SerializeObject(optionCountList));
            HttpContext.Session.SetString("PreImage", "data-images\\" + updateProduct.ProductImages?.FileName ?? "");
            HttpContext.Session.SetInt32("VariantCount", variantCount);
            HttpContext.Session.SetInt32("ItemCount", fullProductItems.Count);
        }
        private List<List<string>> getAllCombination(List<List<string>> lists, int depth = 0, List<string> currentCombination = null)
        {
            currentCombination = currentCombination ?? new List<string>();

            if (depth == lists.Count)
            {
                return new List<List<string>>
                {
                    new List<string>(currentCombination)
                };
            }

            var result = new List<List<string>>();

            foreach (var item in lists[depth])
            {
                currentCombination.Add(item);
                result.AddRange(getAllCombination(lists, depth + 1, currentCombination));
                currentCombination.RemoveAt(currentCombination.Count - 1);
            }

            return result;
        }
    }
}
