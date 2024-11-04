using GenericRepository.GenericRepository;
using ShoeStore_Api.Models;
using ShoeStore_Api.Models.Tables;
using ShoeStore_Api.Repositories.Users;

namespace ShoeStore_Api.Services.Users
{
    public class DiscountServices : IDiscountServices
    {
        private readonly IGenericRepository<Discount, string> discountRepo;
        private readonly ProductDiscountRepository productDiscountRepo;

        public DiscountServices(IGenericRepository<Discount, string> discountRepo,ProductDiscountRepository productDiscountRepo)
        {
            this.discountRepo = discountRepo;
            this.productDiscountRepo = productDiscountRepo;
        }

        public bool AddDiscount(Discount discount)
        {
            if(discount.DiscountId==null||discount.DiscountCode==null||discount==null)
            {
                throw new ArgumentNullException("discount is null!");
            }
            int result=this.discountRepo.Insert(discount);
            return result > 0;
        }

        public bool AddProductDiscount(ProductDiscount productDiscount)
        {
            if (productDiscount.ProductId == null || productDiscount.DiscountId == null)
                throw new ArgumentNullException("ProductDiscount is null");
             return productDiscountRepo.AddProductDiscount(productDiscount);
        }

        public bool deleteDiscount(string discountId)
        {
           if(discountId==null)
            {
                throw new ArgumentNullException("discountId is null");
            }
           var discount=discountRepo.SelectWithKey(discountId);
           discount.IsDelete = true;
           int result = this.discountRepo.Update(discount);
           return result > 0;
        }

        public bool DeleteProductDiscount(ProductDiscount productDiscount)
        {
            if (productDiscount.ProductId == null || productDiscount.DiscountId == null)
                throw new ArgumentNullException("ProductDiscount is null");

            return productDiscountRepo.RemoveProductDiscount(productDiscount);
        }

        

        public Discount getDiscountById(string discountId)
        {
            if(discountId == null)
            {
                throw new ArgumentNullException("discountId is null");
            }
            return this.discountRepo.SelectWithKey(discountId);
        }

        public IEnumerable<Discount> getDiscounts()
        {
            return this.discountRepo.Select().Where(x=>x.IsDelete==false).ToList();
        }

        public bool updateDiscount(Discount discount)
        {
            if (discount.DiscountId == null || discount.DiscountCode == null || discount==null)
            {
                throw new ArgumentNullException("discount is null!");
            }
            int result = this.discountRepo.Update(discount);
            return result > 0;
        }
        public Discount getDiscountByCode(string code)
        {
            if (code == null)
            {
                throw new ArgumentNullException("discountCode is null");
            }
            var discount = discountRepo.Select().Where(x => x.DiscountCode == code).FirstOrDefault();
            if (discount == null)
            {
                throw new ArgumentNullException("invalid discountCode!Can not find discount follow your DiscountCode");
            }
            return discount;
        }

        public IEnumerable<ProductDiscount> getProductDiscountByProduct(string productId)
        {
            if(productId == null)
            {
                throw new ArgumentNullException("productId is null");
            }
            return productDiscountRepo.getProductDiscountByProductId(productId);
        }
    }
}
