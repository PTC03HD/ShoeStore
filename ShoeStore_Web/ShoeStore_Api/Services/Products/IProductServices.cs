using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Services.Products
{
    public interface IProductServices
    {
        public IEnumerable<Product> getProducts();

        public bool addProduct(Product product);

        public bool updateProduct(Product product);

        public bool deleteProduct(string productId);

        public Product getProductById(string productId);
    }
}
