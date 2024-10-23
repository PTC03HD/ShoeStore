using GenericRepository.GenericRepository;
using ShoeStore_Api.Models;
using ShoeStore_Api.Models.Tables;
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
            int result = productRepo.Insert(product);
            return result > 0;
        }

        public bool deleteProduct(string productId)
        {
            if (productId == null)
            {
                throw new ArgumentNullException("ProductId is null");
            }
            int result = this.productRepo.Delete(productId);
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

        public IEnumerable<Product> getProducts()
        {
            return productRepo.Select().ToList();
        }

        public bool updateProduct(Product product)
        {
            if (product.ProductId == null || product.BrandId == null || product.CategoryId == null)
            {
                throw new ArgumentNullException("Product/Category/Brand Id is null");
            }
            int result = productRepo.Update(product);
            return result > 0;
        }
    }
}
