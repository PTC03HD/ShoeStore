using GenericRepository.GenericRepository;
using Microsoft.EntityFrameworkCore;
using ShoeStore_Api.Models.Entity.Products;
using ShoeStore_Api.Models.IActionResult.Products;
using ShoeStore_Api.Models.Tables;
using ShoeStore_Api.Services.ProductItems;

namespace ShoeStore_Api.Services.Products
{
    public class ProductServices : IProductServices
    {
        private readonly IGenericRepository<Product, string> productRepo;
        private readonly IGenericRepository<ProductVariant, string> productVariantRepo;
        private readonly IProductItemServices productItemServices;
        private readonly Ecommerce_DBContext dbcontext;
        public ProductServices(IGenericRepository<Product, string> productRepo, IProductItemServices productItemServices, IGenericRepository<ProductVariant, string> productVariantRepo)
        {
            this.productRepo = productRepo;
            this.productItemServices = productItemServices;
            this.productVariantRepo = productVariantRepo;
        }
        public bool addProduct(Product product)
        {
            if (product.ProductId == null || product.BrandId == null || product.CategoryId == null)
            {
                throw new ArgumentNullException("Product/Category/Brand Id is null");
            }
            product.CreateDate = DateTime.Now;
            productRepo.Insert(product);
            productRepo.SaveChanges();
            return true;
        }

        public bool deleteProduct(string productId)
        {
            if (productId == null)
            {
                throw new ArgumentNullException("ProductId is null");
            }
            Product deleteProduct = productRepo.SelectWithKey(productId);
            deleteProduct.IsDelete = true;
            int result = this.productRepo.Update(deleteProduct);
            productRepo.SaveChanges();
            return result > 0;
        }

        public Product getProductById(string productId)
        {
            if (string.IsNullOrEmpty(productId.Trim()))
            {
                throw new ArgumentNullException("Product Id is invalid");
            }
            Product result = productRepo.SelectWithKey(productId, false, p => p.Brand, p => p.Category);
            return result;
        }

        public IEnumerable<Product> getProducts(int pageNum, int pageSize, string SearchKeyWord = "", string? brandName = "", string? categoryName = "", string? sortOrder = "", decimal? minPrice = 0, decimal? maxPrice = decimal.MaxValue)
        {
            var query = productRepo.Select(false).AsNoTracking().Where(p => !p.IsDelete);

            if (!string.IsNullOrEmpty(SearchKeyWord))
            {
                query = query.Where(p => p.ProductName.ToLower().Contains(SearchKeyWord.Trim().ToLower()));
            }

            if (!string.IsNullOrEmpty(categoryName))
            {
                query = query.Where(p => p.Category.CategoryName.ToLower().Contains(categoryName.Trim().ToLower()));
            }

            if (!string.IsNullOrEmpty(brandName))
            {
                query = query.Where(p => p.Brand.BrandName.ToLower().Contains(brandName.Trim().ToLower()));
            }

            if (minPrice != null && maxPrice != null && (minPrice < maxPrice))
            {
                query = query.Where(p => p.ProductItems.Any(i => i.ProductPrice >= (double)minPrice && i.ProductPrice <= (double)maxPrice));
            }

            if (!string.IsNullOrEmpty(sortOrder))
            {
                query = query.OrderBy(p => p.UpdateDate ?? p.CreateDate);
                if (sortOrder.ToLower().Equals("date-"))
                {
                    query = query.OrderByDescending(p => p.UpdateDate ?? p.CreateDate);
                }
            }

            query = query.Include(p => p.ProductItems)
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Skip((pageNum - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new Product
                {
                    BrandId = p.BrandId,
                    CategoryId = p.CategoryId,
                    CreateDate = p.CreateDate,
                    ProductName = p.ProductName,
                    IsDelete = p.IsDelete,
                    ProductDescription = p.ProductDescription,
                    ProductId = p.ProductId,
                    ProductImages = p.ProductImages,
                    ProductItems = p.ProductItems,
                    Brand = new Brand { BrandId = p.BrandId, BrandName = p.Brand.BrandName },
                    Category = new Category { CategoryId = p.CategoryId, CategoryName = p.Category.CategoryName }
                });
            return query.ToList();
        }

        public int countProduct(string SearchKeyWord = "", string? brandName = "", string? categoryName = "")
        {
            var query = productRepo.Select(false).AsNoTracking().Where(p => !p.IsDelete);

            if (!string.IsNullOrEmpty(SearchKeyWord))
            {
                query = query.Where(p => p.ProductName.ToLower().Contains(SearchKeyWord.Trim().ToLower()));
            }
            if (!string.IsNullOrEmpty(brandName))
            {
                query = query.Where(p => p.Brand.BrandName.ToLower().Contains(brandName.Trim().ToLower()));
            }
            if (!string.IsNullOrEmpty(categoryName))
            {
                query = query.Where(p => p.Category.CategoryName.ToLower().Contains(categoryName.Trim().ToLower()));
            }

            return query.Count();
        }

        public bool updateProduct(Product product)
        {
            if (product.ProductId == null || product.BrandId == null || product.CategoryId == null)
            {
                throw new ArgumentNullException("Product/Category/Brand Id is null");
            }

            product.UpdateDate = DateTime.Now;
            int result = productRepo.Update(product);
            productRepo.SaveChanges();
            return result > 0;
        }

        public bool updateProduct(InputProductModel productModel)
        {
            using (var transaction = productRepo.BeginTransaction())
            {
                try
                {
                    //lấy product cần update
                    var product = productRepo.Select().Where(x => x.ProductId.Equals(productModel.ProductId))
                                    .Include(p => p.ProductItems)
                                    .Include(p => p.Variants).ThenInclude(x => x.VariantOptions).FirstOrDefault();
                    //update Thông tin cơ bản
                    product.ProductName = productModel.ProductName;
                    product.BrandId = productModel.BrandId;
                    product.CategoryId = productModel.CategoryId;
                    product.ProductDescription = productModel.ProductDescription;
                    product.ProductImages = productModel.ProductImages;
                    
                    //lấy variant cần update
                    foreach (var variant in product!.Variants.Where(x => productModel.Variants.Any(y => y.VariantId == x.VariantId)).ToList())
                    {
                        // lấy variant option trong variant
                        var variantItem = productModel.Variants.FirstOrDefault(x => x.VariantId == variant.VariantId);
                        //sủa varaint name
                        variant.VariantName = variantItem!.VariantName;
                        variant.IsDelete = variantItem!.IsDelete;

                        var variantOptionExist = variant.VariantOptions.Select(x => x.VariantOptionId).ToList();

                        //lấy option mới add 
                        var newVariantOptions = variantItem.Options
                            .Where(option => !variantOptionExist.Contains(option.VariantOptionId!))
                            .ToList();

                        foreach (var newOption in newVariantOptions)
                        {
                            variant.VariantOptions.Add(new VariantOption
                            {
                                VariantOptionId = newOption.VariantOptionId!,
                                Option = newOption.Option,
                                Status = newOption.Status
                            });
                        }

                        //lấy option không tồn tại trong cái mới
                        var optionsToRemove = variant.VariantOptions
                            .Where(option => !variantItem.Options.Any(o => o.VariantOptionId == option.VariantOptionId)!)
                            .ToList();

                        //xóa option cũ
                        foreach (var oldOption in optionsToRemove)
                        {
                            variant.VariantOptions.Remove(oldOption);
                        }

                        //update những option còn lại
                        foreach (var option in variant.VariantOptions)
                        {
                            var optionItem = variantItem.Options.FirstOrDefault(x => x.VariantOptionId == option.VariantOptionId);
                            if (optionItem != null)
                            {
                                option.Option = optionItem.Option;
                                option.Status = optionItem.Status;
                                option.IsDelete = optionItem.isDelete ?? false;
                            }
                        }
                    }

                    //lọc productItem mới 
                    var existProductItem = product.ProductItems.Select(x => x.ProductItemId).ToList();
                    var addProductItems = productModel.ProductItems.Where(i => !existProductItem.Contains(i.ProductItemId)).ToList();
                    foreach (var newProItem in addProductItems)
                    {
                        product.ProductItems.Add(new ProductItem()
                        {
                            ProductItemId = newProItem.ProductItemId,
                            ProductPrice = newProItem.ProductPrice,
                            Sku = newProItem.Sku,
                            StockQuantity = newProItem.StockQuantity,
                            VariantImg = newProItem.VariantImg,
                        });
                    }

                    //lọc productItem cần xóa
                    var removeProductItem = product.ProductItems.Where(i => !productModel.ProductItems.Any(m => m.ProductItemId == i.ProductItemId)).ToList();
                    foreach (var proItem in removeProductItem)
                    {
                        product.ProductItems.Remove(proItem);
                    }

                    //udpate product item còn lại
                    foreach (var proItem in product.ProductItems)
                    {
                        var updateProItem = productModel.ProductItems.FirstOrDefault(i => i.ProductItemId == proItem.ProductItemId);
                        if (updateProItem != null)
                        {
                            proItem.ProductPrice = updateProItem.ProductPrice;
                            proItem.Sku = updateProItem.Sku;
                            proItem.IsDelete = updateProItem.isDelete ?? false;
                            proItem.StockQuantity = updateProItem.StockQuantity;
                            proItem.VariantImg = updateProItem.VariantImg;
                        }
                    }

                    //nếu có variant mới thì add thêm
                    foreach (var variant in productModel.Variants.Where(x => product.Variants.All(y => y.VariantId != x.VariantId)).ToList())
                    {
                        product.Variants.Add(new Variant
                        {
                            VariantId = variant.VariantId!,
                            VariantName = variant.VariantName,
                            VariantOptions = variant.Options.Select(x => new VariantOption
                            {
                                VariantOptionId = x.VariantOptionId!,
                                Option = x.Option,
                                Status = x.Status
                            }).ToList(),
                            IsDelete = variant.IsDelete
                        });
                    }

                    var allProductVariants = (from pv in productVariantRepo.Select(true).ToList()
                                              join pi in productItemServices.GetProductItems(product.ProductId).ToList()
                                              on pv.ProductItemId equals pi.ProductItemId
                                              select pv).ToList();
                    foreach (var item in product.ProductItems)
                    {
                        var proVariants = allProductVariants
                            .Where(pv => pv.ProductItemId == item.ProductItemId)
                            .ToList();

                        var options = product.Variants
                            .Select(v => v.VariantOptions
                                .FirstOrDefault(o => item?.Sku?.Contains(o.Option ?? "") ?? false))
                            .Where(o => o != null)
                            .ToList();
                        productVariantRepo.Delete(proVariants);
                        foreach (var option in options)
                        {
                            productVariantRepo.Insert(new ProductVariant()
                            {
                                ProductItemId = item.ProductItemId,
                                VariantOptionId = option.VariantOptionId
                            });
                        }
                    }

                    product.UpdateDate = DateTime.Now;
                    int result = productRepo.Update(product);
                    productRepo.SaveChanges();
                    productVariantRepo.SaveChanges();

                    transaction.Complete();
                }
                catch
                {
                    throw;
                }
            }
            return true;
        }

        public bool addProduct(ProductVariantEntity productVariants)
        {
            if (productVariants == null ||
               productVariants?.Variant == null ||
               productVariants?.Product == null)
            {
                throw new ArgumentNullException("One or more properties of input object is null");
            }
            else if (productVariants.Product.ProductId == null
                    || productVariants.Product.CategoryId == null
                    || productVariants.Product.BrandId == null)
            {
                throw new ArgumentNullException("One or more Product properties field is null");
            }
            else if (productVariants.Variant.Any(v => v.VariantId == null))
            {
                throw new ArgumentNullException("One or more Variant properties field is null");
            }

            using (var transaction = productRepo.BeginTransaction())
            {
                try
                {
                    //add products
                    var insertPro = productVariants.Product;

                    //add variants and options
                    var insertVariants = productVariants.Variant.Select(v =>
                    {
                        var variantId = v.VariantId ?? Guid.NewGuid().ToString();
                        return new Variant
                        {
                            VariantId = variantId,
                            ProductId = insertPro.ProductId,
                            VariantName = string.IsNullOrEmpty(v.VariantName.Trim().ToLower()) ? throw new Exception("Invalid Variant Name") : v.VariantName.Trim().ToLower(),
                            VariantOptions = v.Options.Select(o => new VariantOption
                            {
                                VariantOptionId = Guid.NewGuid().ToString(),
                                VariantId = variantId,
                                Option = o.Option,
                                Status = o.Status
                            }).ToList()
                        };
                    }).DistinctBy(var => var.VariantName).ToList();

                    addProduct(new Product
                    {
                        ProductId = insertPro.ProductId,
                        ProductName = insertPro.ProductName,
                        ProductImages = insertPro.ProductImages,
                        ProductDescription = insertPro.ProductDescription,
                        CategoryId = insertPro.CategoryId,
                        BrandId = insertPro.BrandId,
                        Variants = insertVariants,
                    });

                    //add productItems
                    var variantOptions = insertVariants.Select(iv => iv.VariantOptions.Select(o => o.VariantOptionId).ToList()).ToList();
                    var optionCombination = getAllCombination(variantOptions);
                    foreach (var variantOption in optionCombination)
                    {
                        productItemServices.AddProductItem(new ProductItem
                        {
                            ProductItemId = Guid.NewGuid().ToString(),
                            ProductId = insertPro.ProductId,
                            StockQuantity = 0,
                            ProductPrice = 0
                        }, variantOption);
                    }
                    transaction.Complete();
                }
                catch
                {
                    throw;
                }
            }
            return true;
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
