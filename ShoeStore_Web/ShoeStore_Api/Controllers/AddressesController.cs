using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.IActionResult.Brand;
using ShoeStore_Api.Models;
using ShoeStore_Api.Services.Brands;
using ShoeStore_Api.Models.Tables;
using ShoeStore_Api.Services.Users;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;

namespace ShoeStore_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AddressesController : ControllerBase
    {
        private readonly IAddressServices _addressServices;
        private readonly IUserServices _userServices;
        public AddressesController(IAddressServices addressServices,IUserServices userServices)
        {
            _addressServices = addressServices;
            _userServices = userServices;
        }

        [Authorize]
        [HttpPost]
        [Route("Create")]
        public IActionResult createAddress([FromBody] CreateAddressModel model)
        {
            var UserExist =_userServices.getUserById(model.UserId);
            if(UserExist == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "User doesn't existed!" });
            }
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var userLogin=_userServices.GetUserByEmail(email);
            if (!userLogin.UserId.Equals(UserExist.UserId))
            {
               return Unauthorized(new Response { Message="You don't have permission here",Status= "Error" });
            }
            Address address = new Address()
            {
                AddressId = Guid.NewGuid().ToString(),
                PhoneNumber = model.PhoneNumber,
                City = model.City,
                FullName = model.FullName,
                Province = model.Province,
                Country = model.Country,
                District = model.District,
                Ward = model.Ward,
                ZipCode = model.ZipCode,
                UserId = model.UserId,
            };
            var addresses = _addressServices.getAddressesByUserId(model.UserId);
            if (addresses.IsNullOrEmpty())
            {
                address.IsDefault = true;
            }
            else
            {
                address.IsDefault = false;
            }
            var result = _addressServices.AddAddress(address);
            if (!result)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Address creation failed! Please check Address details and try again." });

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
            var UserExist = _userServices.getUserById(model.UserId);
            if (UserExist == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "User doesn't existed!" });
            }
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var userLogin = _userServices.GetUserByEmail(email);
            if (!userLogin.UserId.Equals(UserExist.UserId))
            {
                return Unauthorized(new Response { Message = "You don't have permission here", Status = "Error" });
            }
            addressExist.PhoneNumber = model.PhoneNumber;
            addressExist.FullName = model.FullName;
            addressExist.Province = model.Province;
            addressExist.City = model.City;
            addressExist.District = model.District;
            addressExist.Ward = model.Ward;
            addressExist.Country = model.Country;
            addressExist.ZipCode = model.ZipCode;
            addressExist.UserId = model.UserId;

            var result = _addressServices.updateAddress(addressExist);
            if (!result)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Address update failed! Please check Address details and try again." });

            return Ok(new Response { Status = "Success", Message = "Address updated successfully!" });
        }

        [Authorize]
        [HttpPost]
        [Route("Delete")]
        public IActionResult delete([FromBody]string addressId)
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
            var result = _addressServices.deleteAddress(addressId);
            if (!result)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Address delete failed! Please check Address details and try again." });

            return Ok(new Response { Status = "Success", Message = "Address deleted successfully!" });
        }

        [Authorize(Roles ="Admin")]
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
                        City = item.City,
                        District = item.District,
                        Ward=item.Ward,
                        Country = item.Country,
                        ZipCode = item.ZipCode,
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
        public IActionResult getAllByUserId(string userId)
        {
            var userExist=_userServices.getUserById(userId);
            if (userExist == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "User doesn't existed!" });
            }
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var userLogin = _userServices.GetUserByEmail(email);
            if (!userLogin.UserId.Equals(userId))
            {
                return Unauthorized(new Response { Message = "You don't have permission here", Status = "Error" });
            }
            try
            {
                var addresses = _addressServices.getAddressesByUserId(userId);
                List<AddressResponse> addressesView = new List<AddressResponse>();
                foreach (var item in addresses)
                {
                    addressesView.Add(new AddressResponse
                    {
                        AddressId = item.AddressId,
                        PhoneNumber = item.PhoneNumber,
                        FullName = item.FullName,
                        Province = item.Province,
                        City = item.City,
                        District = item.District,
                        Ward = item.Ward,
                        Country = item.Country,
                        ZipCode = item.ZipCode,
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
            var addresses = _addressServices.getAddressesByUserId(model.UserId);
            try
            {
                foreach (var item in addresses)
                {
                    item.IsDefault = false;
                    _addressServices.updateAddress(item);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Address update failed!" });
            }

            addressExist.IsDefault = true;

            var result = _addressServices.updateAddress(addressExist);
            if (!result)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Address update failed! Please check Address details and try again." });

            return Ok(new Response { Status = "Success", Message = "This Address has been setted to default successfully!" });
        }

    }
}
