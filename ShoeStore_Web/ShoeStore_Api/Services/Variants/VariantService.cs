using GenericRepository.GenericRepository;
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
            return genericRepository.Select(x => x.ProductId == productId).Where(x=>x.IsDelete==false).ToList();
        }

        public bool updateVariants(Variant variant)
        {
            if (variant == null || variant.VariantId == null || variant.ProductId == null)
            {
                throw new ArgumentNullException("Invalid update variant, please check again!");
            }
            int result = genericRepository.Update(variant);
            return result > 0;
        }
    }
}
