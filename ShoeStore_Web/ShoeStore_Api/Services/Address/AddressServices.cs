using GenericRepository.GenericRepository;
using ShoeStore_Api.Models;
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
            if(address.AddressId==null || address.ZipCode==null || address.Country==null || address.PhoneNumber==null)
            {
                throw new ArgumentNullException("Address is null");
            }
            int result=_addressRepo.Insert(address);
            return result > 0;
        }

        public bool deleteAddress(string addressId)
        {
            if (addressId == null)
            {
                throw new ArgumentNullException("AddressId is null");
            }
            int result = this._addressRepo.Delete(addressId);
            return result > 0;
        }

        public IEnumerable<Address> getAddresses()
        {
            return _addressRepo.Select().ToList();
        }

        public Address getAddressById(string addressId)
        {
            if (addressId == null)
            {
                throw new ArgumentNullException("AddressId is null");
            }
            return _addressRepo.SelectWithKey(addressId);
        }

        public IEnumerable<Address> getAddressesByUserId(string userId)
        {
            if(userId == null)
            {
                throw new ArgumentNullException("UserId is null");
            }
            return _addressRepo.Select().Where(x=>x.UserId==userId).ToList();
        }

        public bool updateAddress(Address address)
        {
            if (address.AddressId == null || address.ZipCode == null || address.Country == null || address.PhoneNumber == null)
            {
                throw new ArgumentNullException("Address is null");
            }
            int result= _addressRepo.Update(address);
            return result > 0;
        }

        
    }
}
