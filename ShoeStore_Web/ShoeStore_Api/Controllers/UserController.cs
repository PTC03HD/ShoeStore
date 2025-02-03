using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShoeStore_Api.Models.IActionResult.Address;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.IActionResult.User;
using ShoeStore_Api.Models.Tables;
using ShoeStore_Api.Services.Brands;
using ShoeStore_Api.Services.Users;
using System.Security.Claims;

namespace ShoeStore_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserServices _userServices;
        private readonly IAddressServices _addressServices;
        public UserController(IUserServices userServices, IAddressServices addressServices)
        {
            _userServices = userServices;
            _addressServices = addressServices;
        }


        [Authorize(Roles = "Admin")]
        [HttpGet]
        [Route("All")]
        public IActionResult GetAll()
        {
            try
            {
                var users = _userServices.getUsers().Where(x => x.IsAdmin == false);
                List<UserResponse> usersView = new List<UserResponse>();
                foreach (var item in users)
                {
                    IEnumerable<AddressResponse> addressResponses = new List<AddressResponse>();
                    var addresses = _addressServices.getAddresses().Where(x => x.IsDelete == false && x.UserId == item.UserId).ToList();
                    addressResponses = addresses.Select(res => new AddressResponse
                    {
                        AddressId = res.AddressId,
                        PhoneNumber = res.PhoneNumber,
                        FullName = res.FullName,
                        Province = res.Province,
                        SpecificAddress = res.SpecificAddress,
                        District = res.District,
                        Ward = res.Ward,
                        Country = res.Country,
                        MapLocation = res.MapLocation,
                        UserId = res.UserId,
                        IsDefault = res.IsDefault,
                    });
                    usersView.Add(new UserResponse
                    {
                        UserId = item.UserId,
                        Username = item.Username,
                        UserEmail = item.UserEmail,
                        UpdateAt = item.UpdateAt,
                        CreateAt = item.CreateAt,
                        UserPicture = item.UserPicture,
                        IsAdmin = item.IsAdmin,
                        IsDelete = item.IsDelete,
                        Dob = item.Dob,
                        Fullname = item.Fullname,
                        Gender = item.Gender,
                        Phonenumber = item.Phonenumber,
                        AddressList = addressResponses
                    });
                }
                return Ok(usersView);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [Authorize]
        [HttpGet]
        [Route("Information")]
        public IActionResult GetInformation()
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var user = _userServices.GetUserByEmail(email);
            var userRes = new UserResponse
            {
                UserId = user.UserId,
                Username = user.Username,
                UserEmail = user.UserEmail,
                UpdateAt = user.UpdateAt,
                CreateAt = user.CreateAt,
                UserPicture = user.UserPicture,
                Phonenumber = user.Phonenumber,
                Dob = user.Dob,
                Gender = user.Gender,
                Fullname = user.Fullname,
                IsDelete = user.IsDelete,
                IsAdmin = user.IsAdmin,
            };
            return Ok(userRes);
        }

        [Authorize]
        [HttpPost]
        [Route("UpdatePassword")]
        public IActionResult UpdatePassword([FromBody] UpdatePasswordModel updatePassword)
        {
            try
            {
                var email = User.FindFirst(ClaimTypes.Email)?.Value;
                var user = _userServices.GetUserByEmail(email);
                if (user != null && BCrypt.Net.BCrypt.Verify(updatePassword.oldPassword, user.UserPassword) && user.IsActivate && !user.IsDelete)
                {
                    if (updatePassword.newPassword.Equals(updatePassword.confirmPassword)
                        && !updatePassword.oldPassword.Equals(updatePassword.newPassword))
                    {
                        user.UserPassword = BCrypt.Net.BCrypt.HashPassword(updatePassword.newPassword);
                        _userServices.updateUser(user);
                        return Ok(new Response { Status = "Success", Message = "User Password is update successfull!" });
                    }
                }
                return StatusCode(StatusCodes.Status404NotFound, new Response { Status = "Error", Message = "Wrong Password! Please check Infor details and try again." });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [Authorize]
        [HttpPost]
        [Route("UpdateUser")]
        public IActionResult UpdateUserInfor([FromBody] UpdateUserModel model)
        {

            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var userExist = _userServices.GetUserByEmail(email);

            userExist.UpdateAt = DateTime.Now;
            userExist.UserPicture = model.Picture;
            userExist.Username = model.Username;
            userExist.Fullname = model.Fullname;
            userExist.Phonenumber = model.Phonenumber;
            userExist.Gender = model.Gender;
            userExist.Dob = model.Dob;
            try
            {
                _userServices.updateUser(userExist);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Update User Infor failed! Please check Infor details and try again." });
            }
            return Ok(new Response { Status = "Success", Message = "User Information updated successfully!" });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Route("Delete")]
        public IActionResult DeleteUser(string userId)
        {
            var userExist = _userServices.getUserById(userId);
            if (userExist == null)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "User doesn't existed!" });
            try
            {
                _userServices.deleteUser(userId);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Delete User failed!.Please try again." });
            }
            return Ok(new Response { Status = "Success", Message = "Delete User successfully!" });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Route("Unban")]
        public IActionResult UnbanUser(string userId)
        {
            var userExist = _userServices.getUserById(userId);
            if (userExist == null)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "User doesn't existed!" });
            try
            {
                _userServices.unbanUser(userId);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Unban User failed!.Please try again." });
            }
            return Ok(new Response { Status = "Success", Message = "Unban User successfully!" });
        }

        [Authorize]
        [HttpPost]
        [Route("ResetPassword")]
        public IActionResult ResetPassword([FromBody] ResetPasswordModel model)
        {

            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var userExist = _userServices.GetUserByEmail(email);

            if (!BCrypt.Net.BCrypt.Verify(model.OldPassword, userExist.UserPassword))
            {
                return BadRequest("OldPassword not correct");
            }
            if (!model.NewPassword.Equals(model.ConfirmPassword))
            {
                return BadRequest("Confirm password not correct with NewPassword");
            }
            userExist.UserPassword = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
            try
            {
                _userServices.updateUser(userExist);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Reset Password failed!Check again." });
            };
            return Ok(new Response { Status = "Success", Message = "Reset password successfully" });
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Route("Create")]
        public IActionResult CreateUser([FromBody] CreateUserModel model)
        {

            var user = new User()
            {
                UserId = Guid.NewGuid().ToString(),
                UserEmail = model.Email,
                UserPicture = model.Picture,
                UserPassword = BCrypt.Net.BCrypt.HashPassword(model.Password),
                IsActivate = true,
                CreateAt = DateTime.Now,
                Username = model.Username,
                IsDelete = false,
                IsAdmin = false,
            };
            try
            {
                _userServices.AddUser(user);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Add User failed! Please check Infor details and try again." });
            }
            return Ok(new Response { Status = "Success", Message = "Add User successfully!" });
        }
    }
}
