using GenericRepository.GenericRepository;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Services.VariantOptions
{
    public class VariantOptionServices : IVariantOptionServices
    {
        private readonly IGenericRepository<VariantOption, string> genericRepository;
        public VariantOptionServices(IGenericRepository<VariantOption, string> genericRepository)
        {
            this.genericRepository = genericRepository;
        }
        public bool addVariantOption(VariantOption option)
        {
            if (option == null || option.VariantOptionId == null || option.VariantId == null)
            {
                throw new ArgumentNullException("Invalid add variant option. Please check again!");
            }
            int result = genericRepository.Insert(option);
            genericRepository.SaveChanges();
            return result > 0;
        }

        public bool addVariantOption(IEnumerable<VariantOption> options)
        {
            if (options.IsNullOrEmpty() || options.Any(o => o.VariantOptionId == null || o.VariantId == null))
            {
                throw new ArgumentNullException("Invalid add variant option. Please check again!");
            }
            int result = genericRepository.Insert(options);
            genericRepository.SaveChanges();
            return result > 0;
        }

        public bool deleteVariantOption(string optionId)
        {
            if (string.IsNullOrEmpty(optionId))
            {
                throw new ArgumentNullException("opiton id is null");
            }
            var option = genericRepository.SelectWithKey(optionId);
            option.IsDelete = true;
            int result = genericRepository.Update(option);
            genericRepository.SaveChanges();
            return result > 0;
        }

        public VariantOption getVariantOptionById(string optionId)
        {
            if(string.IsNullOrEmpty(optionId))
            {
                throw new ArgumentNullException("option id is null");
            }
            return genericRepository.SelectWithKey(optionId);
        }

        public IEnumerable<VariantOption> getVariantOptionByVariantId(string VariantId)
        {
            if (string.IsNullOrEmpty(VariantId))
            {
                throw new ArgumentNullException("variant id is null");
            }
            return genericRepository.Select(x => x.VariantId.Equals(VariantId)).Where(x => x.IsDelete == false).ToList();
        }

        public bool updateVariantOption(VariantOption option)
        {
            if (option == null || option.VariantOptionId == null || option.VariantId == null)
            {
                throw new ArgumentNullException("Invalid update variant option. Please check again!");
            }
            int result = genericRepository.Update(option);
            genericRepository.SaveChanges();
            return result > 0;
        }
    }
}
