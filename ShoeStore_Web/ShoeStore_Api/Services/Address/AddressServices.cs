using GenericRepository.GenericRepository;
using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Services.Brands
{
    public class AddressServices : IAddressServices
    {
        private readonly IGenericRepository<Address, string> _addressRepo;
        public AddressServices(IGenericRepository<Address, string> addressRepo)
        {
            this._addressRepo = addressRepo;
        }

        public bool AddAddress(Address address)
        {
            if (address.AddressId == null || address.SpecificAddress == null || address.MapLocation == null || address.Country == null || address.PhoneNumber == null)
            {
                throw new ArgumentNullException("Address is null");
            }
            var userAddress = _addressRepo.Select(x => x.UserId == address.UserId).ToList();
            if (address.IsDefault ?? false)
            {
                userAddress.ForEach(x => x.IsDefault = false);
                _addressRepo.Update(userAddress);
            }
            int result = _addressRepo.Insert(address);
            _addressRepo.SaveChanges();
            return result > 0;
        }

        public bool deleteAddress(string addressId)
        {
            if (addressId == null)
            {
                throw new ArgumentNullException("AddressId is null");
            }
            var address = _addressRepo.SelectWithKey(addressId);
            address.IsDelete = true;
            int result = this._addressRepo.Update(address);
            _addressRepo.SaveChanges();
            return result > 0;
        }

        public IEnumerable<Address> getAddresses()
        {
            return _addressRepo.Select().Where(x => x.IsDelete == false).ToList();
        }

        public Address getAddressById(string addressId)
        {
            if (addressId == null)
            {
                throw new ArgumentNullException("AddressId is null");
            }
            return _addressRepo.SelectWithKey(addressId);
        }

        public bool updateAddress(Address address)
        {
            if (address.AddressId == null || address.SpecificAddress == null || address.MapLocation == null || address.Country == null || address.PhoneNumber == null)
            {
                throw new ArgumentNullException("Address is null");
            }
            int result = _addressRepo.Update(address);
            _addressRepo.SaveChanges();
            return result > 0;
        }


    }
}
