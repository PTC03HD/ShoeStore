using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using ShoeStore_View.Model.Respone.Auth;
using ShoeStore_View.Services.CallApi;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ShoeStore_View.Pages.Auth
{
    [AllowAnonymous]
    public class ForgotPasswordModel : PageModel
    {

        [BindProperty]
        public InputModel InputForgot { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "Vui lòng nhập Email")]
            [EmailAddress(ErrorMessage = "Email không hợp lệ")]
            [Display(Name = "Nhập chính xác địa chỉ email")]
            public string Email { get; set; }
        }

        public IAuthenticateServices authenticateServices { get; set; }
        public ForgotPasswordModel(IAuthenticateServices authenticateServices)
        {
            this.authenticateServices = authenticateServices;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var response = await authenticateServices.ForgotPasswordAsync(new ShoeStore_Api.Models.IActionResult.Auth.ForgotPasswordModel
            {
                Email = InputForgot.Email
            });
            if (!response.IsSuccessStatusCode && response.Error?.Content != null)
            {
                var errorResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<MessageRespone>(response.Error.Content);
                ErrorMessage = errorResponse.Message;
            }
            else
            {
                TempData["SuccessMessage"] = "Vui lòng xác nhận tài khoản qua email";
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
