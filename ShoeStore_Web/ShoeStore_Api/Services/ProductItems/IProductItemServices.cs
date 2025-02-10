using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Services.ProductItems
{
    public interface IProductItemServices
    {
        public IEnumerable<ProductItem> GetProductItems(string productId = "");
        public IEnumerable<ProductItem> GetProductItems(int pageNum, int pageSize, string productId = "");
        public ProductItem GetProductItemById(string id);
        public bool AddProductItem(ProductItem productItem, IEnumerable<string> variantOptionIds);
        public bool UpdateProductItem(ProductItem productItem, IDictionary<string, bool> variantOptionIds);
        public bool DeleteProductItem(string id);
        public bool UpdateProductItem(ProductItem productItem);
        public IEnumerable<VariantOption> GetVariantOptionsByProductItemId(string productItemId);
        public int countProductItem(string productId = "");
        public List<ProductItem> getProductItemByListOption(List<string> optioniDs, string productId);


	}
}
