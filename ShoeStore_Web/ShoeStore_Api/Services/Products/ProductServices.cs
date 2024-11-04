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

        public IEnumerable<Product> getProducts(int pageNum, int pageSize, string SearchKeyWord="")
        {
            var query = productRepo.Select(false);

            if(!string.IsNullOrEmpty(SearchKeyWord)) {
                query = query.Where(p => p.ProductName.ToLower().Contains(SearchKeyWord.Trim().ToLower()));
            }

            query = query.Include(p => p.ProductItems)
                .Skip((pageNum - 1) * pageSize)
                .Take(pageSize);
            return query.ToList();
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
