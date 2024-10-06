using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Microsoft.IdentityModel.Tokens;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.Tables;
using ShoeStore_Api.Services.InvalidateTokens;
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
        private readonly IUserServices _userManager;
        private readonly IInvalidateTokenServices _tokenManage;
        private readonly IConfiguration _configuration;
        private static readonly object _lock = new object();

        public AuthenticateController(
            IUserServices userManager,
            IConfiguration configuration,
            IInvalidateTokenServices tokenManage)
        {
            _userManager = userManager;
            _configuration = configuration;
            _tokenManage = tokenManage;
        }

        [HttpPost]
        [Route("login")]
        public IActionResult Login([FromBody] LoginModel model)
        {
            var user = _userManager.GetUserByEmail(model.Email);
            if (user != null && user.UserPassword == model.Password)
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
                _userManager.updateUser(user);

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
            try
            {
                lock (_lock)
                {
                    string token = getRequestToken();
                    var existingInvalidToken = _tokenManage.GetInvalidTokenWithKey(token);
                    if (existingInvalidToken != null)
                    {
                        return BadRequest("user already logout!");
                    }
                    _tokenManage.AddInvalidateToken(new InvalidatedToken
                    {
                        TokenId = token,
                        ExpiryTime = DateTime.Now
                    });
                    return Ok(token);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("register")]
        public IActionResult Register([FromBody] RegisterModel model)
        {
            var userExists = _userManager.GetUserByEmail(model.Email);
            if (userExists != null)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "User already exists!" });

            User user = new User()
            {
                UserId = Guid.NewGuid().ToString(),
                UserEmail = model.Email,
                Username = model.Username,
                UserPassword = model.Password
            };
            //tao user moi
            var result = _userManager.AddUser(user);
            if (!result)
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = "User creation failed! Please check user details and try again." });

            return Ok(new Response { Status = "Success", Message = "User created successfully!"  });
        }

        [HttpPost]
        [Route("refresh-token")]
        public IActionResult RefreshToken(TokenModel tokenModel)
        {
            if (tokenModel is null)
            {
                return BadRequest("Invalid client request");
            }

            //lay thong tin nguoi dung tu token het han
            var principal = GetPrincipalFromExpiredToken(tokenModel.AccessToken);
            if (principal == null)
            {
                return BadRequest("Invalid access token or refresh token");
            }

            string email = principal.FindFirst(ClaimTypes.Email)?.Value;

            var user = _userManager.GetUserByEmail(email);

            if (user == null || user.RefreshToken != tokenModel.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.Now)
            {
                return BadRequest("Invalid access token or refresh token");
            }

            lock (_lock)
            {
                var newAccessToken = CreateToken(principal.Claims.ToList());
                var newRefreshToken = GenerateRefreshToken();

                user.RefreshToken = newRefreshToken;
                _userManager.updateUser(user);

                return new ObjectResult(new
                {
                    accessToken = new JwtSecurityTokenHandler().WriteToken(newAccessToken),
                    refreshToken = newRefreshToken
                });
            }
        }

        [Authorize]
        [HttpPost]
        [Route("revoke-all")]
        public IActionResult RevokeAll()
        {
            string token = getRequestToken();
            if (checkInvalidToken(token)) return BadRequest("this token is expire or invalid");

            lock (_lock)
            {
                var users = _userManager.getUsers();
                foreach (var user in users)
                {
                    user.RefreshToken = null;
                    _userManager.updateUser(user);
                }
            }

            return NoContent();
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
            var a = _tokenManage.GetInvalidTokenWithKey(tokenId);
            if (a == null) return false;
            return true;
        }
    }
}
