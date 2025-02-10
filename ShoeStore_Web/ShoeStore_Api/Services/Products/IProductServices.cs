using ShoeStore_Api.Models.Entity.Products;
using ShoeStore_Api.Models.IActionResult.Products;
using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Services.Products
{
    public interface IProductServices
    {
        public IEnumerable<Product> getProducts(int page = 1, int pageSize = 10, string SearchKeyWord=null, string? brandName = "", string? categoryName = "", string? sortOrder = "", decimal? minPrice = 0, decimal? maxPrice = decimal.MaxValue);
        public int countProduct(string SearchKeyWord = "", string? brandName = "", string? categoryName = "");
		public bool addProduct(Product product);
        public bool addProduct(ProductVariantEntity productVariants);
        public bool updateProduct(Product product);
        public bool updateProduct(InputProductModel productModel);
        public bool deleteProduct(string productId);
        public Product getProductById(string productId);
    }
}
