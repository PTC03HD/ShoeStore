using ShoeStore_Api.Models;
using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Services.Users
{
    public interface IDiscountServices
    {
        public IEnumerable<Discount> getDiscounts();

        public bool AddDiscount(Discount discount);

        public bool updateDiscount(Discount discount);

        public bool deleteDiscount(string discountId);

        public Discount getDiscountById(string discountId);

        public Discount getDiscountByCode(string code);

        public bool AddProductDiscount(ProductDiscount productDiscount);

        public bool DeleteProductDiscount(ProductDiscount productDiscount);
        public IEnumerable<ProductDiscount> getProductDiscountByProduct(string productId);
        
    }
}
