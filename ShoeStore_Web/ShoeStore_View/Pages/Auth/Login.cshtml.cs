using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoeStore_View.Model;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_View.Services.CallApi;
using ShoeStore_View.Services.Cookie;
using System.ComponentModel.DataAnnotations;

namespace ShoeStore_View.Pages.Auth
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        [BindProperty]
        public InputModel Input { get; set; }

        public string ReturnUrl { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public ICookieServices cookieServices { get; set; }
        public IAuthenticateServices authenticateServices { get; set; }

        public LoginModel(ICookieServices cookieServices,  IAuthenticateServices authenticateServices)
        {
            this.cookieServices = cookieServices;
            this.authenticateServices = authenticateServices;
        }

        public class InputModel
        {
            [Required(ErrorMessage = "Vui lòng nhập Email")]
            [Display(Name = "Nhập email của bạn")]
            [EmailAddress(ErrorMessage = "Email không hợp lệ")]
            public string Email { set; get; }

            [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
            [DataType(DataType.Password)]
            [Display(Name = "Mật khẩu")]
            public string Password { get; set; }

            [Display(Name = "Nhớ thông tin đăng nhập?")]
            public bool RememberMe { get; set; }
        }

        public void OnGet(string? returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }
            returnUrl = returnUrl ?? Url.Content("~/");
            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            ErrorMessage = null;
            var respone = await authenticateServices.LoginAsync(new ShoeStore_Api.Models.IActionResult.Auth.LoginModel
            {
                Email = Input.Email,
                Password = Input.Password
            });
            if(respone.IsSuccessStatusCode)
            {
                cookieServices.SetToken(respone.Content.Token, respone.Content.RefreshToken, respone.Content.Expiration);
                TempData["SuccessMessage"] = "Đăng nhập thành công!";
                return Redirect("/");
            }
            else
            {
                ErrorMessage = "Email hoặc mật khẩu không đúng";
            }

            returnUrl = returnUrl ?? Url.Content("~/");
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }
            return Page();
        }
    }
}
