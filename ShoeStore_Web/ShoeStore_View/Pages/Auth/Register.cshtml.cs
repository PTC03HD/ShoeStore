using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_View.Model.Respone.Auth;
using ShoeStore_View.Services.CallApi;
using ShoeStore_View.Services.Cookie;
using ShoeStore_View.Services.RandomUsername;
using System.ComponentModel.DataAnnotations;

namespace ShoeStore_View.Pages.Auth
{
    [AllowAnonymous]
    public class RegisterModel : PageModel
    {

        [BindProperty]
        public InputModel InputRegiser { get; set; }

        public string ReturnUrl { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }


        // Lớp InputModel chứa thông tin Post tới dùng để tạo User
        public class InputModel
        {
            [Required(ErrorMessage = "Vui lòng nhập Email")]
            [EmailAddress(ErrorMessage = "Email không hợp lệ")]
            [Display(Name = "Địa chỉ Email")]
            public string Email { get; set; }

            [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
            [StringLength(100, ErrorMessage = "{0} dài từ {2} đến {1} ký tự.", MinimumLength = 3)]
            [DataType(DataType.Password)]
            [Display(Name = "Mật khẩu")]
            public string Password { get; set; }

            [DataType(DataType.Password)]
            [Display(Name = "Nhập lại mật khẩu")]
            [Required(ErrorMessage = "Vui lòng nhập xác nhận mật khẩu")]
            [Compare("Password", ErrorMessage = "Mật khẩu không giống nhau")]
            public string ConfirmPassword { get; set; }
        }
        public IAuthenticateServices authenticateServices { get; set; }

        public RegisterModel(IAuthenticateServices authenticateServices)
        {
            this.authenticateServices = authenticateServices;
        }

        public async Task OnGetAsync(string? returnUrl = null)
        {
            returnUrl = returnUrl ?? Url.Content("~/");
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            ErrorMessage = null;
            if (!InputRegiser.Password.Equals(InputRegiser.ConfirmPassword))
            {
                ErrorMessage = "Mật khẩu không khớp nhau";
            }
            else
            {
                var response = await authenticateServices.RegisterAsync(new ShoeStore_Api.Models.IActionResult.Auth.RegisterModel
                {
                    Username = UsernameGenerator.GenerateUsername(),
                    Password = InputRegiser.Password,
                    Email = InputRegiser.Email
                });

                if (!response.IsSuccessStatusCode && response.Error?.Content != null)
                {
                    var errorResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<MessageRespone>(response.Error.Content);
                    ErrorMessage = errorResponse.Message;
                }
                else
                {
                    TempData["SuccessMessage"] = "Vui lòng check email để kích hoạt tài khoản!";
                }
            }

            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }
            if (ModelState.IsValid)
            {
                return RedirectToPage("./Login");
            }
            return Page();
        }
    }
}
