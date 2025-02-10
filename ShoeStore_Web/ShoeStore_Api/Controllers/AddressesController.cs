using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using ShoeStore_Api.Models.IActionResult.Address;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.Tables;
using ShoeStore_Api.Services.Brands;
using ShoeStore_Api.Services.Users;
using System.Security.Claims;

namespace ShoeStore_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AddressesController : ControllerBase
    {
        private readonly IAddressServices _addressServices;
        private readonly IUserServices _userServices;
        public AddressesController(IAddressServices addressServices, IUserServices userServices)
        {
            _addressServices = addressServices;
            _userServices = userServices;
        }

        [Authorize]
        [HttpPost]
        [Route("Create")]
        public IActionResult createAddress([FromBody] CreateAddressModel model)
        {

            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var userExist = _userServices.GetUserByEmail(email);

            Address address = new Address()
            {
                AddressId = Guid.NewGuid().ToString(),
                PhoneNumber = model.PhoneNumber.Trim(),
                SpecificAddress = model.SpecificAddress.Trim(),
                FullName = model.FullName.Trim(),
                Province = model.Province.Trim(),
                Country = model.Country.Trim(),
                District = model.District.Trim(),
                Ward = model.Ward.Trim(),
                MapLocation = model.MapLocation.Trim(),
                UserId = userExist.UserId,
                IsDelete = false,
                IsDefault = model.IsDefault
            };
            var addresses = _addressServices.getAddresses().Where(x => x.UserId == userExist.UserId).ToList();
            if (addresses.IsNullOrEmpty())
            {
                address.IsDefault = true;
            }
            try
            {
                _addressServices.AddAddress(address);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Address creation failed! Please check Address details and try again." });
            }

            return Ok(new Response { Status = "Success", Message = "Address created successfully!" });
        }

        [Authorize]
        [HttpPost]
        [Route("Update")]
        public IActionResult update([FromBody] UpdateAddressModel model)
        {

            var addressExist = _addressServices.getAddressById(model.AddressId);
            if (addressExist == null)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Address doesn't existed!" });
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var userExist = _userServices.GetUserByEmail(email);
            if (!userExist.UserId.Equals(addressExist.UserId))
            {
                return Unauthorized(new Response { Message = "You don't have permission here", Status = "Error" });
            }
            addressExist.PhoneNumber = model.PhoneNumber;
            addressExist.FullName = model.FullName;
            addressExist.Province = model.Province;
            addressExist.SpecificAddress = model.SpecificAddress;
            addressExist.District = model.District;
            addressExist.Ward = model.Ward;
            addressExist.Country = model.Country;
            addressExist.MapLocation = model.MapLocation;

            try
            {
                _addressServices.updateAddress(addressExist);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Address update failed! Please check Address details and try again." });
            }


            return Ok(new Response { Status = "Success", Message = "Address updated successfully!" });
        }

        [Authorize]
        [HttpPost]
        [Route("Delete")]
        public IActionResult delete([FromBody] string addressId)
        {
            var addressExist = _addressServices.getAddressById(addressId);
            if (addressExist == null)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Address doesn't existed!" });
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var userLogin = _userServices.GetUserByEmail(email);
            if (!userLogin.UserId.Equals(addressExist.UserId))
            {
                return Unauthorized(new Response { Message = "You don't have permission here", Status = "Error" });
            }
            try
            {
                _addressServices.deleteAddress(addressId);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Address delete failed! Please check Address details and try again." });
            }

            return Ok(new Response { Status = "Success", Message = "Address deleted successfully!" });
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        [Route("All")]
        public IActionResult getAll()
        {
            try
            {
                var addresses = _addressServices.getAddresses();
                List<AddressResponse> addressesView = new List<AddressResponse>();
                foreach (var item in addresses)
                {
                    addressesView.Add(new AddressResponse
                    {
                        AddressId = item.AddressId,
                        PhoneNumber = item.PhoneNumber,
                        FullName = item.FullName,
                        Province = item.Province,
                        SpecificAddress = item.SpecificAddress,
                        District = item.District,
                        Ward = item.Ward,
                        Country = item.Country,
                        MapLocation = item.MapLocation,
                        UserId = item.UserId,
                        IsDefault = item.IsDefault,
                    });
                }
                return Ok(addressesView);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet]
        [Route("User/All")]
        public IActionResult getAllByUserId()
        {

            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var userLogin = _userServices.GetUserByEmail(email);
            try
            {
                var addresses = _addressServices.getAddresses().Where(x => x.UserId == userLogin.UserId);
                List<AddressResponse> addressesView = new List<AddressResponse>();
                foreach (var item in addresses)
                {
                    addressesView.Add(new AddressResponse
                    {
                        AddressId = item.AddressId,
                        PhoneNumber = item.PhoneNumber,
                        FullName = item.FullName,
                        Province = item.Province,
                        SpecificAddress = item.SpecificAddress,
                        District = item.District,
                        Ward = item.Ward,
                        Country = item.Country,
                        MapLocation = item.MapLocation,
                        UserId = item.UserId,
                        IsDefault = item.IsDefault,
                    });
                }
                return Ok(addressesView);
            }
            catch (Exception ex)
            {
                return BadRequest(new Response { Status = "Error", Message = "error at get all by user!" });
            }
        }

        [Authorize]
        [HttpPost]
        [Route("SetDefault")]
        public IActionResult setAddressDefault([FromBody] SetAddressDefaultModel model)
        {
            var addressExist = _addressServices.getAddressById(model.AddressId);
            if (addressExist == null)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Address doesn't existed!" });
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var userLogin = _userServices.GetUserByEmail(email);
            if (!userLogin.UserId.Equals(addressExist.UserId))
            {
                return Unauthorized(new Response { Message = "You don't have permission here", Status = "Error" });
            }

            var addressDefault = _addressServices.getAddresses().Where(x => x.IsDefault == true).FirstOrDefault();
            addressDefault.IsDefault = false;
            addressExist.IsDefault = true;
            try
            {
                _addressServices.updateAddress(addressDefault);
                _addressServices.updateAddress(addressExist);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Address update failed!" });
            }

            return Ok(new Response { Status = "Success", Message = "This Address has been setted to default successfully!" });
        }

    }
}
