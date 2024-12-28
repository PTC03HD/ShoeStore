using GenericRepository.GenericRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Services.Variants
{
    public class VariantService : IVariantServices
    {
        private readonly IGenericRepository<Variant, string> genericRepository;
        public VariantService(IGenericRepository<Variant, string> genericRepository)
        {
            this.genericRepository = genericRepository;
        }
        public bool addVariants(Variant variant)
        {
            if(variant == null || variant.VariantId == null || variant.ProductId == null)
            {
                throw new ArgumentNullException("Variant Id is null!");
            }
            int result = genericRepository.Insert(variant);
            genericRepository.SaveChanges();
            return result > 0;
        }

        public bool addVariants(IEnumerable<Variant> variants)
        {
            if (variants.IsNullOrEmpty())
            {
                throw new ArgumentNullException("Variants input is invalid!");
            }
            int result = genericRepository.Insert(variants);
            genericRepository.SaveChanges();
            return result > 0;
        }

        public bool deleteVariants(string variantId)
        {
            if (variantId == null)
            {
                throw new ArgumentNullException("Variant Id is null!");
            }
            var deleteVariant = genericRepository.SelectWithKey(variantId);
            deleteVariant.IsDelete = true;
            int result = genericRepository.Update(deleteVariant);
            genericRepository.SaveChanges();
            return result > 0;
        }

        public Variant getVariantById(string variantId)
        {
            if(variantId == null)
            {
                throw new ArgumentNullException("Variant Id is null!");
            }
            return genericRepository.SelectWithKey(variantId);
        }

        public IEnumerable<Variant> getVariants(string productId)
        {
            return genericRepository.Select(x => x.ProductId == productId).Include(v => v.VariantOptions).ToList();
        }

        public bool updateVariants(Variant variant)
        {
            if (variant == null || variant.VariantId == null || variant.ProductId == null)
            {
                throw new ArgumentNullException("Invalid update variant, please check again!");
            }
            int result = genericRepository.Update(variant);
            genericRepository.SaveChanges();
            return result > 0;
        }
    }
}
