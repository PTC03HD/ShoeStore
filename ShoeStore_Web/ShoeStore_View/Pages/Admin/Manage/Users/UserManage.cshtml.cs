using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using ShoeStore_Api.Models.IActionResult.Auth;
using ShoeStore_Api.Models.IActionResult.Categories;
using ShoeStore_Api.Models.IActionResult.User;
using ShoeStore_Api.Services.Users;
using ShoeStore_View.Model;
using ShoeStore_View.Services.CallApi;
using ShoeStore_View.Services.Cookie;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace ShoeStore_View.Pages.Admin.Manage.Users
{

    public class UserManageModel : PageModel
    {
        [BindProperty]
        public CreateUserModel createUser { get; set; }
        [BindProperty]
        public string UserId { get; set; }
        [BindProperty]
        public string Action { get; set; }

        public string ErrorMes {  get; set; }

        public class CreateUserModel
        {
            public string Email { get; set; }
            public string Password { get; set; }
            public string Username { get; set; }
            public string Picture { get; set; }
        }
        public List<UserResponse> Responses { get; set; } = new List<UserResponse>();
        public ShoeStore_View.Services.CallApi.IUserServices userServices { get; set; }

        public UserManageModel(ShoeStore_View.Services.CallApi.IUserServices userServices)
        {
            this.userServices = userServices;
        }

        public async Task<IActionResult> OnGetAsync(string? returnUrl = null)
        {
            var respone = await userServices.GetAllAsync();
            if (respone.IsSuccessStatusCode)
            {
                Responses = respone.Content;
            }
            if (!respone.IsSuccessStatusCode && respone.Error.Content != null)
            {
                return RedirectToPage("/Error");
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            switch (Action)
            {
                case "Insert":
                    var responseInsert = await userServices.CreateUserAsync(new ShoeStore_Api.Models.IActionResult.User.CreateUserModel
                    {
                        Email = createUser.Email,
                        Password = createUser.Password,
                        Picture = createUser.Picture,
                        Username = createUser.Username
                    });

                    if (!responseInsert.IsSuccessStatusCode && responseInsert.Error.Content != null)
                    {
                        ErrorMes = responseInsert.Error.Content;
                    }
                    break;
                case "Delete":
                    var responseDelete = await userServices.DeleteUserAsync(UserId);

                    if (!responseDelete.IsSuccessStatusCode && responseDelete.Error?.Content != null)
                    {
                        ErrorMes = responseDelete.Error.Content;
                    }
                    break;
                default: 
                    break;
            }

            return await OnGetAsync(returnUrl);
            
            
        }
    }
}
