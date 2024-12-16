using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Services.Variants
{
    public interface IVariantServices
    {
        public IEnumerable<Variant> getVariants(string productId);
        public bool addVariants(Variant variant);
        public bool addVariants(IEnumerable<Variant> variants);
        public bool updateVariants(Variant variant);
        public bool deleteVariants(string variantId);
        public Variant getVariantById(string variantId);

    }
}
