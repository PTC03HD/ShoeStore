using GenericRepository.GenericRepository;
using Microsoft.EntityFrameworkCore;
using ShoeStore_Api.Models;
using ShoeStore_Api.Models.Tables;
using System.Linq.Expressions;
using static Org.BouncyCastle.Asn1.Cmp.Challenge;

namespace ShoeStore_Api.Services.Products
{
    public class ProductServices : IProductServices
    {
        private readonly IGenericRepository<Product, string> productRepo;
        public ProductServices(IGenericRepository<Product, string> productRepo)
        {
            this.productRepo = productRepo;
        }
        public bool addProduct(Product product)
        {
            if (product.ProductId == null || product.BrandId == null || product.CategoryId == null)
            {
                throw new ArgumentNullException("Product/Category/Brand Id is null");
            }
            product.CreateDate = DateTime.Now;
            int result = productRepo.Insert(product);
            return result > 0;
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
            return result > 0;
        }

        public Product getProductById(string productId)
        {
            if (productId == null)
            {
                throw new ArgumentNullException("Product Id is null");
            }
            Product result = productRepo.SelectWithKey(productId);
            return result;
        }

        public IEnumerable<Product> getProducts(int pageNum, int pageSize, string SearchKeyWord="", string? brandName = "", string? categoryName = "", string? sortOrder = "", decimal? minPrice = 0, decimal? maxPrice = decimal.MaxValue)
        {
            var query = productRepo.Select(false).AsNoTracking();

            if(!string.IsNullOrEmpty(SearchKeyWord)) {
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

            if(minPrice != null && maxPrice != null && (minPrice < maxPrice))
            {
				query = query.Where(p => p.ProductItems.Any(i => i.ProductPrice >= (double)minPrice && i.ProductPrice <= (double)maxPrice));
			}

			if (!string.IsNullOrEmpty(sortOrder))
            {
				query = query.OrderBy(p => p.UpdateDate ?? p.CreateDate);
				if (sortOrder.ToLower().Equals("date-"))
                {
                    query = query.OrderByDescending(p => p.UpdateDate??p.CreateDate);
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
			var query = productRepo.Select(false).AsNoTracking();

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
            return result > 0;
        }
    }
}
