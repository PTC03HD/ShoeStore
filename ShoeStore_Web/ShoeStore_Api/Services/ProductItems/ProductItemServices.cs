using GenericRepository.DbContext_;
using GenericRepository.GenericRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ShoeStore_Api.Models.IActionResult.ProductItems;
using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Services.ProductItems
{
    public class ProductItemServices : IProductItemServices
    {
        private readonly IGenericRepository<ProductItem, string> productItemRepo;
        private readonly IGenericRepository<VariantOption, string> variantOptionRepo;
        private readonly IGenericRepository<ProductVariant, object> productVariantRepo;

        public ProductItemServices(IGenericRepository<ProductItem, string> productItemRepo, IGenericRepository<VariantOption, string> variantOptionRepo, IGenericRepository<ProductVariant, object> productVariantRepo)
        {
            this.productItemRepo = productItemRepo;
            this.variantOptionRepo = variantOptionRepo;
            this.productVariantRepo = productVariantRepo;
        }

        public bool AddProductItem(ProductItem productItem, IEnumerable<string> variantOptionIds)
        {
            if (string.IsNullOrEmpty(productItem.ProductId) || string.IsNullOrEmpty(productItem.ProductItemId) || variantOptionIds == null)
            {
                throw new ArgumentNullException("Invalid product item, please check again!");
            }
            var options = variantOptionRepo.Select().Where(op => variantOptionIds.Contains(op.VariantOptionId)).ToList();
            string sku = string.Join("-", options.Select(o => o.Option));
            productItem.Sku = sku;
            int result = productItemRepo.Insert(productItem);
            productItemRepo.SaveChanges();

            foreach (var variantOpId in variantOptionIds)
            {
                result = productVariantRepo.Insert(new ProductVariant
                {
                    ProductItemId = productItem.ProductItemId,
                    VariantOptionId = variantOpId
                });
            }
            productVariantRepo.SaveChanges();
            return result > 0;
        }

        public bool DeleteProductItem(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                throw new ArgumentNullException("Product Item Id is null or empty");
            }
            ProductItem deleteItem = productItemRepo.SelectWithKey(id) ?? throw new ArgumentNullException("Product Item is not existed");
            deleteItem.IsDelete = true;
            int result = productItemRepo.Update(deleteItem);
            productItemRepo.SaveChanges();
            return result > 0;
        }

        public ProductItem GetProductItemById(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                throw new ArgumentNullException("Product Item Id is null or empty");
            }
            return productItemRepo.Select(p => p.ProductItemId == id).FirstOrDefault() ?? throw new ArgumentNullException("Product Item is not existed");
        }

        public IEnumerable<ProductItem> GetProductItems(string productId = "")
        {
            if (string.IsNullOrEmpty(productId))
            {
                return productItemRepo.Select().ToList();
            }
            return productItemRepo.Select(p => p.ProductId == productId && !p.IsDelete).ToList() ?? throw new ArgumentNullException("Product Item is not existed");
        }

        public IEnumerable<ProductItem> GetProductItems(int pageNum, int pageSize, string productId = "")
        {
            var query = productItemRepo.Select(false).AsNoTracking();
            if (!string.IsNullOrEmpty(productId))
            {
                query = query.Where(p => p.ProductId == productId & !p.IsDelete);
            }
            query = query.Skip((pageNum - 1) * pageSize).Take(pageSize);
            return query.ToList();
        }

        public bool UpdateProductItem(ProductItem productItem, IDictionary<string, bool> variantOptionIds)
        {
            if (string.IsNullOrEmpty(productItem.ProductId) || string.IsNullOrEmpty(productItem.ProductItemId) || variantOptionIds == null || productItem.ProductItemId == null)
            {
                throw new ArgumentNullException("Invalid product item, please check again!");
            }
            var variantOption = new List<VariantOption>();
            variantOption.AddRange(variantOptionRepo.Select(x => variantOptionIds.Keys.Contains(x.VariantOptionId)) ?? throw new ArgumentNullException("Variant option is not existed!"));

            foreach (var variantOp in variantOptionIds)
            {
                if (variantOp.Value)
                {
                    productVariantRepo.Insert(new ProductVariant
                    {
                        VariantOptionId = variantOp.Key,
                        ProductItemId = productItem.ProductItemId,
                    });
                }
                else
                {
                    object productVariantPK = new
                    {
                        VariantOptionId = variantOp.Key,
                        ProductItemId = productItem.ProductItemId,
                    };
                    productVariantRepo.Delete(productVariantPK);
                }
            }
            int result = productItemRepo.Update(productItem);
            productItemRepo.SaveChanges();
            productVariantRepo.SaveChanges();
            return result > 0;
        }

        public bool UpdateProductItem(ProductItem productItem)
        {
            if (string.IsNullOrEmpty(productItem.ProductId) || string.IsNullOrEmpty(productItem.ProductItemId) || productItem.ProductItemId == null)
            {
                throw new ArgumentNullException("Invalid product item, please check again!");
            }
            int result = productItemRepo.Update(productItem);
            return result > 0;
        }

        public IEnumerable<VariantOption> GetVariantOptionsByProductItemId(string productItemId)
        {
            if (string.IsNullOrEmpty(productItemId))
            {
                throw new ArgumentNullException("Product Item Id is null or empty");
            }
            List<ProductVariant> productVariants = productVariantRepo.Select(x => x.ProductItemId == productItemId).ToList();
            List<VariantOption> variantOptions = new List<VariantOption>();
            foreach (var item in productVariants)
            {
                var variantOp = variantOptionRepo.SelectWithKey(item.VariantOptionId);
                if (variantOp.IsDelete == false)
                    variantOptions.Add(variantOp);
            }
            return variantOptions;
        }

        public int countProductItem(string productId = "")
        {
            var query = productItemRepo.Select(false).AsNoTracking();
            if(!string.IsNullOrWhiteSpace(productId))
            {
                query = query.Where(pi => pi.ProductId == productId);
            }
            return query.Count();
        }


        public List<ProductItem> getProductItemByListOption(List<string> optioniDs, string productId)
        {

            List<ProductVariant> productVariants = productVariantRepo.Select(x => x.VariantOptionId == optioniDs[0]).ToList();

            foreach (var item in optioniDs)
            {
                productVariants = productVariants.Where(x => x.VariantOptionId == item).ToList();
            }
            List<ProductItem> productItems = new List<ProductItem>();
            if (productVariants.Count > 0)
            {
                foreach (var item in productVariants)
                {
                    productItems.Add(productItemRepo.SelectWithKey(item.ProductItemId));
                }
            }
            productItems = productItems.Where(x => x.ProductId == productId).ToList();
            return productItems;
        }
    }
}
