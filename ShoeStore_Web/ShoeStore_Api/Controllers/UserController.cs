using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.IActionResult.Categories;
using ShoeStore_Api.Models.Tables;
using ShoeStore_Api.Services.Users;
using System.Security.Claims;

namespace ShoeStore_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserServices _userServices;
        public UserController(IUserServices userServices) {  _userServices = userServices; }


        [Authorize(Roles ="Admin")]
        [HttpGet]
        [Route("All")]
        public IActionResult GetAll()
        {
            try
            {
                var users = _userServices.getUsers();
                List<UserResponse> usersView = new List<UserResponse>();
                foreach (var item in users)
                {
                    usersView.Add(new UserResponse
                    {
                        UserId = item.UserId,
                        Username = item.Username,
                        UserEmail = item.UserEmail,
                        UpdateAt = item.UpdateAt,
                        CreateAt = item.CreateAt,
                        UserPicture = item.UserPicture,
                        IsAdmin = item.IsAdmin,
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
            var user  = _userServices.GetUserByEmail(email);
            var userRes = new UserResponse
            {
                UserId = user.UserId,
                Username = user.Username,
                UserEmail = user.UserEmail,
                UpdateAt = user.UpdateAt,
                CreateAt = user.CreateAt,
                UserPicture = user.UserPicture,
                IsAdmin = user.IsAdmin,
            };
            return Ok(userRes);
        }

        [Authorize]
        [HttpPost]
        [Route("UpdateUser")]
        public IActionResult UpdateUserInfor([FromBody]UpdateUserModel model)
        {
            
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var userExist = _userServices.GetUserByEmail(email);
            
            userExist.UpdateAt=DateTime.Now;
            userExist.UserPicture = model.Picture;
            userExist.Username = model.Username;
            try
            {
                _userServices.updateUser(userExist);
            }catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Update User Infor failed! Please check Infor details and try again." });
            }
            return Ok(new Response { Status = "Success", Message = "User Information updated successfully!" });
        }

        [Authorize(Roles ="Admin")]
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
            }catch(Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Delete User failed!.Please try again." });
            }
            return Ok(new Response { Status = "Success", Message = "Delete User successfully!" });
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
            }catch(Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Reset Password failed!Check again." });
            };
            return Ok(new Response { Status = "Success", Message = "Reset password successfully" });
        }
    }
}
