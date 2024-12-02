using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Services.VariantOptions
{
    public interface IVariantOptionServices
    {
        public IEnumerable<VariantOption> getVariantOptionByVariantId(string VariantId);
        public bool addVariantOption(VariantOption option);
        public bool addVariantOption(IEnumerable<VariantOption> options);
        public bool updateVariantOption(VariantOption option);
        public bool deleteVariantOption(string optionId);
        public VariantOption getVariantOptionById(string optionId);
    }
}
