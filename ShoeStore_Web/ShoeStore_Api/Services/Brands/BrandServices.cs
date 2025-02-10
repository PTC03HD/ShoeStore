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
                throw new ArgumentNullException("BrandName is null");
            }
            int result = brandRepo.Insert(brand);
            brandRepo.SaveChanges();
            return result > 0;
        }

        public bool deleteBrand(string brandId)
        {
            if (brandId == null)
            {
                throw new ArgumentNullException("BrandId is null");
            }
            var deletedBr = this.brandRepo.SelectWithKey(brandId);
            deletedBr.IsDelete = true;
            int result = this.brandRepo.Update(deletedBr);
            brandRepo.SaveChanges();
            return result > 0;
        }

        public Brand getBrandById(string brandId)
        {
            if (brandId == null)
            {
                throw new ArgumentNullException("BrandId is null");
            }
            return brandRepo.SelectWithKey(brandId);
        }

        public Brand getBrandByName(string name)
        {
            if (name == null)
            {
                throw new ArgumentNullException("BrandName is null");
            }
            return brandRepo.Select().Where(x => x.BrandName.ToLower().Trim() == name.ToLower().Trim() && x.IsDelete==false).FirstOrDefault();
        }

        public IEnumerable<Brand> getBrands()
        {
            return brandRepo.Select().Where(x=>x.IsDelete==false).ToList();
        }

        public bool updateBrand(Brand brand)
        {
            if (brand.BrandName == null)
            {
                throw new ArgumentNullException("BrandName is null!");
            }
            int result = brandRepo.Update(brand);
            brandRepo.SaveChanges();
            return result > 0;
        }
    }

}
