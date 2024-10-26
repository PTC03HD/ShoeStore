using GenericRepository.GenericRepository;
using Microsoft.IdentityModel.Tokens;
using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Services.ProductItems
{
    public class ProductItemServices : IProductItemServices
    {
        private readonly IGenericRepository<ProductItem, string> genericRepository;

        public ProductItemServices(IGenericRepository<ProductItem, string> genericRepository)
        {
            this.genericRepository = genericRepository;
        }

        public bool AddProductItem(ProductItem productItem)
        {
            if (string.IsNullOrEmpty(productItem.ProductId) || string.IsNullOrEmpty(productItem.ProductItemId))
            {
                throw new ArgumentNullException("Invalid product item, please check again!");
            }
            int result = genericRepository.Insert(productItem);
            return result > 0;
        }

        public bool DeleteProductItem(string id)
        {
            if(string.IsNullOrEmpty(id))
            {
                throw new ArgumentNullException("Product Item Id is null or empty");
            }
            ProductItem deleteItem = genericRepository.SelectWithKey(id);
            deleteItem.IsDelete = true;
            int result = genericRepository.Update(deleteItem);
            return result > 0;
        }

        public ProductItem GetProductItemById(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                throw new ArgumentNullException("Product Item Id is null or empty");
            }
            return genericRepository.Select(p => p.ProductItemId == id).FirstOrDefault();
        }

        public IEnumerable<ProductItem> GetProductItems(string productId)
        {
            if (string.IsNullOrEmpty(productId))
            {
                throw new ArgumentNullException("Product Id is null or empty");
            }
            return genericRepository.Select(p => p.ProductId == productId);
        }

        public bool UpdateProductItem(ProductItem productItem)
        {
            if (string.IsNullOrEmpty(productItem.ProductId) || string.IsNullOrEmpty(productItem.ProductItemId))
            {
                throw new ArgumentNullException("Invalid product item, please check again!");
            }
            int result = genericRepository.Update(productItem);
            return result > 0;
        }
    }
}
