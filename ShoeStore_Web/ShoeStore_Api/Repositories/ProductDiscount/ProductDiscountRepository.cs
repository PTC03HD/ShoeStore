using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Repositories.Users
{
    public class ProductDiscountRepository
    {

        private readonly Ecommerce_DBContext _DBContext;
        public ProductDiscountRepository(Ecommerce_DBContext dbContext)
        {
            _DBContext = dbContext;
        }

        public bool AddProductDiscount(ProductDiscount productDiscount)
        {
            _DBContext.ProductDiscounts.Add(productDiscount);
            int result =_DBContext.SaveChanges();
            return result > 0;
        }

        public bool RemoveProductDiscount(ProductDiscount productDiscount)
        {
            _DBContext.ProductDiscounts.Remove(productDiscount);
            int result=_DBContext.SaveChanges();
            return result > 0;
        }
        public IEnumerable<ProductDiscount> getProductDiscountByProductId(string productId)
        {
            var productdiscounts =_DBContext.ProductDiscounts.Where(x => x.ProductId==productId).ToList();
            return productdiscounts;
        }
    }
}
