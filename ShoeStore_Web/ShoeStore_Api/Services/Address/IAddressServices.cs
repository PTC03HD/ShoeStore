using ShoeStore_Api.Models;
using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Services.Brands
{
    public interface IAddressServices
    {
        public IEnumerable<Address> getAddresses();
        public IEnumerable<Address> getAddressesByUserId(string userId);

        public bool AddAddress(Address address);

        public bool updateAddress(Address address);

        public bool deleteAddress(string addressId);

        public Address getAddressById(string addressId);


    }
}
