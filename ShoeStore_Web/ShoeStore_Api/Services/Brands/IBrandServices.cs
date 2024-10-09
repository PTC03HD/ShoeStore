using ShoeStore_Api.Models;
using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Services.Brands
{
    public interface IBrandServices
    {
        public IEnumerable<Brand> getBrands();

        public bool AddBrand(Brand brand);

        public bool updateBrand(Brand brand);

        public bool deleteBrand(string brandId);

        public Brand getBrandById(string brandId);

        public Brand getBrandByName(string name);
    }
}
