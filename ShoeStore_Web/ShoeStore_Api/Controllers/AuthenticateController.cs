using MailKit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Microsoft.IdentityModel.Tokens;
using Org.BouncyCastle.Crypto.Generators;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.Tables;
using ShoeStore_Api.Services.InvalidateTokens;
using ShoeStore_Api.Services.Mail;
using ShoeStore_Api.Services.SMS;
using ShoeStore_Api.Services.Users;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ShoeStore_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticateController : ControllerBase
    {
        private readonly IMailServices _emailService;
        private readonly IUserServices _userService;
        private readonly IInvalidateTokenServices _tokenService;
        private readonly IConfiguration _configuration;
        private readonly TwilioVerifyService _twilioService;
        private static readonly object _lock = new object();

        public AuthenticateController(
            IMailServices emailService,
            IUserServices userService,
            IConfiguration configuration,
            TwilioVerifyService twilioService,
            IInvalidateTokenServices tokenService)
        {
            _emailService = emailService;
            _userService = userService;
            _configuration = configuration;
            _tokenService = tokenService;
            _twilioService = twilioService;
        }

        [HttpPost]
        [Route("Login")]
        public IActionResult Login([FromBody] LoginModel model)
        {
            if (!ModelState.IsValid)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = ModelState.ToString() });
            }

            var user = _userService.GetUserByEmail(model.Email);
            if (user != null && BCrypt.Net.BCrypt.Verify(model.Password, user.UserPassword) && user.IsActivate && !user.IsDelete)
            {
                var authClaims = new List<Claim>
                {
                    new Claim(ClaimTypes.Email, user.UserEmail),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                };
                authClaims.Add(new Claim(ClaimTypes.Role, user.IsAdmin?"Admin":"User"));

                //tao jwt token dua tren claims
                var token = CreateToken(authClaims);
                //tao jwt refresh token
                var refreshToken = GenerateRefreshToken();

                //lay thoi gian song cua RefreshToken
                bool check = int.TryParse(_configuration["JWT:RefreshTokenValidityInDays"], out int refreshTokenValidityInDays);

                user.RefreshToken = refreshToken;
                user.RefreshTokenExpiryTime = DateTime.Now.AddDays(refreshTokenValidityInDays);

                //update lai jwt token va refresh token
                _userService.updateUser(user);

                return Ok(new
                {
                    Token = new JwtSecurityTokenHandler().WriteToken(token),
                    RefreshToken = refreshToken,
                    Expiration = token.ValidTo
                });
            }
            return Unauthorized();
        }

        [Authorize]
        [HttpPost]
        [Route("Logout")]
        public IActionResult Logout()
        {
            if (!ModelState.IsValid)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = ModelState.ToString() });
            }
            try
            {
                lock (_lock)
                {
                    string token = getRequestToken();
                    var existingInvalidToken = _tokenService.GetInvalidTokenWithKey(token);
                    if (existingInvalidToken != null)
                    {
                        return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "User Already logout!" });
                    }
                    _tokenService.AddInvalidateToken(new InvalidatedToken
                    {
                        TokenId = token,
                        ExpiryTime = DateTime.Now
                    });
                    return Ok(new Response { Status = "Error", Message = "Logout Successfully" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = ex.Message });
            }
        }

        [HttpPost]
        [Route("Register")]
        public IActionResult Register([FromBody] RegisterModel model)
        {
            if (!ModelState.IsValid)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = ModelState.ToString() });
            }
            if (!_emailService.isValidEmail(model.Email))
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Email does not exist, please check again!" });
            }
            //check xem mail dc dang ki chua
            var userExists = _userService.GetUserByEmail(model.Email);
            if (userExists != null && userExists.IsActivate &&  !userExists.IsDelete)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "User already exists!" });
            }

            string userId = null;
            if (userExists == null)
            {
                userId = Guid.NewGuid().ToString();
                //tao tai khoan truoc r kich hoat sau
                User user = new User()
                {
                    UserId = userId,
                    UserEmail = model.Email,
                    Username = model.Username,
                    CreateAt = DateTime.Now,
                    UserPassword = BCrypt.Net.BCrypt.HashPassword(model.Password),
                    UserPicture = "/data-images/5ee082781b8c41406a2a50a0f32d6aa6.jpg",
                    IsActivate = false
                };
                //tao user moi
                try
                {
                    _userService.AddUser(user);
                }
                catch
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "User creation failed! Please check user details and try again." });
                }
            }

            //gui link xac nhan email
            var token = _emailService.GenerateToken(userId??userExists.UserId);
            var confirmLink = Url.Action("ConfirmEmail", "Authenticate", new { Token = token, ActionName = "Register"}, Request.Scheme);

            _emailService.SendEmail(model.Email, "XÁC NHẬN ĐĂNG KÝ", $"Xác nhận email đăng ký tài khoản của bạn bằng cách nhấp vào liên kết sau: <a href='{confirmLink}'>Xác nhận email</a>");

            return Ok(new Response { Status = "Success", Message = "User registered successfully! Please check your email to confirm." });
        }

        [HttpPost]
        [Route("ForgotPassword")]
        public IActionResult ForgotPassword([FromBody] ForgotPasswordModel model)
        {
            if (!ModelState.IsValid)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = ModelState.ToString() });
            }
            if (!_emailService.isValidEmail(model.Email))
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Email does not exist, please check again!" });
            }
            //check xem mail dc dang ki chua
            var userExists = _userService.GetUserByEmail(model.Email);
            if (userExists == null || !(userExists??new Models.Tables.User()).IsActivate || (userExists ?? new Models.Tables.User()).IsDelete)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid User Account!" });
            }

            //gui link xac nhan email
            var token = _emailService.GenerateToken(userExists.UserId);
            var confirmLink = Url.Action("ConfirmEmail", "Authenticate", new { Token = token, ActionName = "ForgotPass" }, Request.Scheme);

            _emailService.SendEmail(model.Email, "XÁC NHẬN ĐỔI MẬT KHẨU", $"Đã có hành động cố gắng thay đổi mật khẩu trên tài khoản bạn, vui lòng xác nhận đó là bạn: <a href='{confirmLink}'>Xác nhận email</a>");

            return Ok(new Response { Status = "Success", Message = "Change user password successfully! Please check your email to confirm." });
        }

        [HttpGet]
        public IActionResult ConfirmEmail([FromQuery]ConfirmEmailModel confirmEmail)
        {
            if (!ModelState.IsValid || confirmEmail.actionName == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = ModelState.ToString() });
            }
            var claims = new ClaimsPrincipal();
            User activeUser = null;
            try
            {
                var existingInvalidToken = _tokenService.GetInvalidTokenWithKey(confirmEmail.token);
                if (existingInvalidToken != null)
                {
                    throw new Exception("Token Not Available!");
                }
                claims = _emailService.ValidateToken(confirmEmail.token);
                _tokenService.AddInvalidateToken(new InvalidatedToken
                {
                    TokenId = confirmEmail.token,
                    ExpiryTime = DateTime.Now
                });
                activeUser = _userService.getUserById(claims.FindFirst("UserId")?.Value);
                if (confirmEmail.actionName == "Register")
                {
                    activeUser.IsActivate = true;
                    _userService.updateUser(activeUser);
                }
                else if (confirmEmail.actionName == "ForgotPass")
                {
                    string newPassword = Guid.NewGuid().ToString("N").Substring(0, 8);
                    activeUser.RefreshToken = null;
                    activeUser.UserPassword = BCrypt.Net.BCrypt.HashPassword(newPassword);
                    _userService.updateUser(activeUser);
                    _emailService.SendEmail(activeUser.UserEmail, "MẬT KHẨU MỚI!", $"xác nhận thành công, mật khẩu mới cho tài khoản bạn là: {newPassword}");
                }
                else
                {
                    throw new Exception("Invalid Action");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = ex.Message });
            }
            return Ok(new Response { Status = "Success", Message = "User Active/Reset Successfully" });
        }

        [HttpPost]
        [Route("refresh-token")]
        public IActionResult RefreshToken(TokenModel tokenModel)
        {
            if (!ModelState.IsValid)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = ModelState.ToString() });
            }

            if (tokenModel is null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid client request" });
            }

            //lay thong tin nguoi dung tu token het han
            var principal = GetPrincipalFromExpiredToken(tokenModel.AccessToken);
            if (principal == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid access token or refresh token" });
            }

            string email = principal.FindFirst(ClaimTypes.Email)?.Value;

            var user = _userService.GetUserByEmail(email);

            if (user == null || user.RefreshToken != tokenModel.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.Now)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "Invalid access token or refresh token" });
            }

            lock (_lock)
            {
                var newAccessToken = CreateToken(principal.Claims.ToList());
                var newRefreshToken = GenerateRefreshToken();

                user.RefreshToken = newRefreshToken;
                _userService.updateUser(user);

                return new ObjectResult(new
                {
                    accessToken = new JwtSecurityTokenHandler().WriteToken(newAccessToken),
                    refreshToken = newRefreshToken,
                    expiration = newAccessToken.ValidTo
                });
            }
        }

        [Authorize]
        [HttpPost]
        [Route("revoke-all")]
        public IActionResult RevokeAll()
        {
            if (!ModelState.IsValid)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = ModelState.ToString() });
            }

            string token = getRequestToken();
            if (checkInvalidToken(token)) return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "this token is expire or invalid" });

            lock (_lock)
            {
                var users = _userService.getUsers();
                foreach (var user in users)
                {
                    user.RefreshToken = null;
                    _userService.updateUser(user);
                }
            }

            return NoContent();
        }
        [Authorize]
        [HttpPost]
        [Route("sendVerification")]
        public async Task<IActionResult> SendVerificationCode([FromBody] string phoneNumber)
        {
            var status = await _twilioService.SendVerificationCode(phoneNumber);
            return Ok(new { Status = status });
        }

        [Authorize]
        [HttpPost]
        [Route("verifyVerification")]
        public async Task<IActionResult> VerifyCode([FromBody] VerifyRequest request)
        {
            var isValid = await _twilioService.VerifyCode(request.PhoneNumber, request.Code);
            if (isValid)
            {
                return Ok(new { Message = "Phone number verified successfully!" });
            }
            return BadRequest(new { Message = "Invalid code." });
        }


        private JwtSecurityToken CreateToken(List<Claim> authClaims)
        {
            //lay secret tu config
            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]));
            //lay thoi gian ton tai cua jwt token tu config
            bool check = int.TryParse(_configuration["JWT:TokenValidityInMinutes"], out int tokenValidityInMinutes);

            //tao token dua tren claim
            var token = new JwtSecurityToken(
                    expires: DateTime.Now.AddMinutes(tokenValidityInMinutes),
                    claims: authClaims,
                    signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
                );

            return token;
        }

        private static string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        private ClaimsPrincipal? GetPrincipalFromExpiredToken(string? token)
        {
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = false, //khong kiem tra audience cua token
                ValidateIssuer = false, //khong kiem tra issuer cua token
                ValidateIssuerSigningKey = true, //kiem tra secret cua token
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"])),
                ValidateLifetime = false //khong kiem tra xem token het han chua
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            //kiem tra xem token co phu hop dieu kien tren ko
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

            if (securityToken is not JwtSecurityToken jwtSecurityToken || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                throw new SecurityTokenException("Invalid token");

            return principal;

        }

        private string getRequestToken()
        {
            var authorizationHeader = HttpContext.Request.Headers["Authorization"].FirstOrDefault();
            var token = authorizationHeader.Substring("Bearer ".Length).Trim();
            return token;
        }

        private bool checkInvalidToken(string tokenId)
        {
            var a = _tokenService.GetInvalidTokenWithKey(tokenId);
            if (a == null) return false;
            return true;
        }
    }
}
