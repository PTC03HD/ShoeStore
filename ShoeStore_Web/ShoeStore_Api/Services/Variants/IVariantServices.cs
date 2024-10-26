using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Services.Variants
{
    public interface IVariantServices
    {
        public IEnumerable<Variant> getVariants();
        public bool addVariants(Variant variant);
        public bool updateVariants(Variant variant);
        public bool deleteVariants(string variantId);
        public Variant getVariantById(string variantId);

    }
}
