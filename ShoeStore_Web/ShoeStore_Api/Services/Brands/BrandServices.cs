using GenericRepository.GenericRepository;
using ShoeStore_Api.Models;
using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Services.Brands
{
    public class BrandServices : IBrandServices
    {
        private readonly IGenericRepository<Brand, string> brandRepo;
        public BrandServices(IGenericRepository<Brand, string> brandRepo)
        {
            this.brandRepo = brandRepo;
        }
        public bool AddBrand(Brand brand)
        {
            if (brand.BrandName == null)
            {
                throw new ArgumentNullException("BrandNamr is null");
            }
            int result = brandRepo.Insert(brand);
            return result > 0;
        }

        public bool deleteBrand(string brandId)
        {
            if (brandId == null)
            {
                throw new ArgumentNullException("brandId is bull");
            }
            var deletedBrand = this.brandRepo.SelectWithKey(brandId);
            if (deleteBrand == null)
            {
                throw new ArgumentNullException("Brand don't existed!");
            }
            int result = this.brandRepo.Delete(brandId);
            return result > 0;
        }

        public Brand getBrandById(string brandId)
        {
            if (brandId == null)
            {
                throw new ArgumentNullException("brandId is null");
            }
            return brandRepo.SelectWithKey(brandId);
        }

        public Brand getBrandByName(string name)
        {
            if (name == null)
            {
                throw new ArgumentNullException("BrandName is null");
            }
            return brandRepo.Select().Where(x => x.BrandName == name).FirstOrDefault();
        }

        public IEnumerable<Brand> getBrands()
        {
            return brandRepo.Select().ToList();
        }

        public bool updateBrand(Brand brand)
        {
            if (brand.BrandName == null)
            {
                throw new ArgumentNullException("BrandName is null!");
            }
            int result = brandRepo.Update(brand);
            return result > 0;
        }
    }

}
