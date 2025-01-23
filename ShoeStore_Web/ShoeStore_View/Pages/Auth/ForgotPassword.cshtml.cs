using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoeStore_View.Model.Respone.Auth;
using ShoeStore_View.Services.CallApi;
using System.ComponentModel.DataAnnotations;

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
            [Required(ErrorMessage = "Please enter Email")]
            [EmailAddress(ErrorMessage = "Invalid email")]
            [Display(Name = "Enter the correct email address")]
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
                TempData["SuccessMessage"] = "Please confirm your account via email";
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
