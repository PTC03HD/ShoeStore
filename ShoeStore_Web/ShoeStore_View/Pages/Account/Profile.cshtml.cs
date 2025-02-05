using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using ShoeStore_Api.Models.IActionResult.Address;
using ShoeStore_Api.Models.IActionResult.User;
using ShoeStore_View.Model.Request.UpdateUser;
using ShoeStore_View.Services.CallApi;
using ShoeStore_View.Services.Cookie;
using ShoeStore_View.Services.Extensions;
using ShoeStore_View.Services.File;

namespace ShoeStore_View.Pages.Account
{
    public class ProfileModel : PageModel
    {
        private readonly IUserServices _userServices;
        private readonly IAddressesServices _addressesServices;
        private readonly ICookieServices _cookieServices;
        private readonly IAuthenticateServices _authenticateServices;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public const string DefaultCountry = "VietNam";
        public IList<AddressResponse> UserAddressList { get; set; }

        [BindProperty]
        public UpdateUserRequest CurrentUser { get; set; } = new UpdateUserRequest();
        [BindProperty]
        public string PhoneWithCountryCode { get; set; }
        [BindProperty]
        public UpdateUserPassword UpdateUserPassword { get; set; } = new UpdateUserPassword();
        [BindProperty]
        public CreateAddressModel AddNewAddress { get; set; } = new CreateAddressModel();
        [BindProperty]
        public UpdateAddressModel UpdateAddress { get; set; } = new UpdateAddressModel();
        public ProfileModel(IUserServices userServices, IWebHostEnvironment webHostEnvironment, IAuthenticateServices authenticateServices, ICookieServices cookieServices, IAddressesServices addressesServices)
        {
            _userServices = userServices;
            _webHostEnvironment = webHostEnvironment;
            _authenticateServices = authenticateServices;
            _cookieServices = cookieServices;
            _addressesServices = addressesServices;
        }
        public async Task<IActionResult> OnGetAsync()
        {
            var userRespone = await _userServices.GetInforAsync();
            if (userRespone != null && userRespone.IsSuccessful)
            {
                var tmpUser = userRespone.Content;
                CurrentUser = new UpdateUserRequest()
                {
                    UserId = tmpUser.UserId,
                    AddressList = tmpUser.AddressList,
                    CreateAt = tmpUser.CreateAt,
                    Dob = tmpUser.Dob,
                    Fullname = tmpUser.Fullname,
                    Gender = tmpUser.Gender,
                    IsAdmin = tmpUser.IsAdmin,
                    IsDelete = tmpUser.IsDelete,
                    Phonenumber = tmpUser.Phonenumber,
                    UpdateAt = tmpUser.UpdateAt,
                    UserEmail = tmpUser.UserEmail,
                    Username = tmpUser.Username,
                    UserPicture = tmpUser.UserPicture
                };
                PhoneWithCountryCode = CurrentUser.Phonenumber;
            }
            else
            {
                return Redirect("/");
            }
            HttpContext.Session.SetString("beforeUser", JsonConvert.SerializeObject(CurrentUser));
            HttpContext.Session.SetString("PreImage", CurrentUser.UserPicture);
            return Page();
        }
        public async Task<IActionResult> OnGetUpdatePhoneNumberAsync()
        {
            TempData["Action"] = "UpdatePhoneNumber";
            return Page();
        }
        public async Task<IActionResult> OnGetAddressPanelAsync()
        {
            TempData["Action"] = "AddressPanel";
            var UserAddressListRespone = await _addressesServices.GetAllByUserIdAsync();
            if (UserAddressListRespone != null && UserAddressListRespone.IsSuccessful)
            {
                UserAddressList = UserAddressListRespone.Content;
            }
            return await OnGetAsync();
        }
        public async Task<IActionResult> OnGetUpdateUserPasswordAsync()
        {
            TempData["Action"] = "UpdateUserPassword";
            return await OnGetAsync();
        }
        public async Task<IActionResult> OnPost()
        {
            ClearNonMatchingFieldErrors(key => key.Contains("User") && !key.Contains("Id") && !key.Contains("List"));
            var beforeUser = JsonConvert.DeserializeObject<UserResponse>(
                HttpContext.Session.GetString("beforeUser") ?? ""
            );
            var preImage = HttpContext.Session.GetString("PreImage") ?? "";
            if (beforeUser != null && !string.IsNullOrWhiteSpace(PhoneWithCountryCode))
            {
                var uploadImage = CurrentUser.UserPictureFile;
                string[] allowedExtensions = new string[] { ".png", ".jpeg", ".jpg" };
                if (!(uploadImage?.IsFileExtensionAllowed(allowedExtensions) ?? false) && uploadImage != null && uploadImage.Length > 0)
                {
                    TempData["Error"] = "Wrong File Extension! Please Upload Again.";
                    return await OnGetAsync();
                }

                if (beforeUser.Fullname != CurrentUser.Fullname ||
                    beforeUser.Username != CurrentUser.Username ||
                    beforeUser.UserEmail != CurrentUser.UserEmail ||
                    beforeUser.Phonenumber != PhoneWithCountryCode ||
                    beforeUser.Gender != CurrentUser.Gender ||
                    beforeUser.Dob != CurrentUser.Dob ||
                    (beforeUser.UserPicture != CurrentUser.UserPicture || uploadImage != null))
                {
                    var relativePath = "";
                    if (uploadImage != null && uploadImage.Length > 0 && !preImage.Equals(uploadImage.FileName))
                    {
                        var uniqueFileName = FileServices.GetUniqueFileName(CurrentUser.UserPictureFile.FileName);
                        var uploads = Path.Combine(_webHostEnvironment.WebRootPath, "data-images");
                        var fullfilePath = Path.Combine(uploads, uniqueFileName);
                        using (var fileStream = new FileStream(fullfilePath, FileMode.Create, FileAccess.Write, FileShare.None))
                        {
                            await uploadImage.CopyToAsync(fileStream);
                        }
                        relativePath = fullfilePath.Substring(fullfilePath.IndexOf(@"\data-images"));
                    }

                    var userRespone = await _userServices.UpdateUserAsync(new UpdateUserModel()
                    {
                        Username = CurrentUser.Username,
                        Fullname = CurrentUser.Fullname,
                        Gender = CurrentUser.Gender,
                        Dob = CurrentUser.Dob,
                        Phonenumber = PhoneWithCountryCode,
                        Picture = relativePath.Count() > 0 ? relativePath : preImage,
                    });
                    if (userRespone != null && userRespone.IsSuccessful)
                    {
                        TempData["SuccessMessage"] = "Update User Information Successfully";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Update User Information Fail!";
                    }
                }
                else
                {
                    TempData["Message"] = "No field changes detected";
                }
            }
            return await OnGetAsync();
        }
        public async Task<IActionResult> OnPostUpdateUserPasswordAsync()
        {
            ClearNonMatchingFieldErrors(key => key.Contains("Password"));
            if (!ModelState.IsValid)
            {
                return await OnGetUpdateUserPasswordAsync();
            }
            var updateUserPasswordRespone = await _userServices.UpdateUserPasswordAsync(new UpdatePasswordModel()
            {
                oldPassword = UpdateUserPassword.oldPassword,
                confirmPassword = UpdateUserPassword.confirmPassword,
                newPassword = UpdateUserPassword.newPassword
            });
            if (updateUserPasswordRespone != null && updateUserPasswordRespone.IsSuccessful)
            {
                TempData["SuccessMessage"] = "Update New Password Successful";
            }
            else
            {
                TempData["ErrorMessage"] = "Update User Password Fail!";
            }
            return await OnGetUpdateUserPasswordAsync();
        }
        public async Task<IActionResult> OnPostLogoutAsync()
        {
            var LogoutRespone = await _authenticateServices.LogoutAsync();
            if (LogoutRespone != null && LogoutRespone.IsSuccessful)
            {
                _cookieServices.RemoveToken();
                TempData["SuccessMessage"] = "Logout Successful!";
                return Redirect("/");
            }
            TempData["ErrorMessage"] = "Logout Fail!";
            return await OnGetAsync();
        }
        public async Task<IActionResult> OnPostCreateAddressAsync()
        {
            AddNewAddress.Country = AddNewAddress.Country ?? DefaultCountry;
            var AddNewAddressRespone = await _addressesServices.CreateAddressAsync(AddNewAddress);
            if (AddNewAddressRespone != null && AddNewAddressRespone.IsSuccessful)
            {
                TempData["SuccessMessage"] = "Add New Address Successful";
            }
            else
            {
                TempData["ErrorMessage"] = "Add New Address Fail!";
            }
            return await OnGetAddressPanelAsync();
        }
        public async Task<IActionResult> OnPostSetDefaultAddressAsync(string AddressId = "")
        {
            var SetDefaultRespone = await _addressesServices.SetDefaultAsync(new SetAddressDefaultModel()
            {
                AddressId = AddressId
            });
            if (SetDefaultRespone != null && SetDefaultRespone.IsSuccessful)
            {
                TempData["SuccessMessage"] = "Set Default Successful";
            }
            else
            {
                TempData["ErrorMessage"] = "Set Default Fail!";
            }
            return await OnGetAddressPanelAsync();
        }
        public async Task<IActionResult> OnPostDeleteAddressAsync(string AddressId = "")
        {
            var DeleteAddressRespone = await _addressesServices.DeleteAddressAsync($"\"{AddressId}\"");
            if (DeleteAddressRespone != null && DeleteAddressRespone.IsSuccessful)
            {
                TempData["SuccessMessage"] = "Delete Address Successful";
            }
            else
            {
                TempData["ErrorMessage"] = "Delete Address Fail!";
            }
            return await OnGetAddressPanelAsync();
        }
        public async Task<IActionResult> OnPostUpdateAddressAsync()
        {
            var updateAddressRespone = await _addressesServices.UpdateAddressAsync(UpdateAddress);
            if (updateAddressRespone != null && updateAddressRespone.IsSuccessful)
            {
                TempData["SuccessMessage"] = "Update Address Successful";
            }
            else
            {
                TempData["ErrorMessage"] = "Update Address Fail!";
            }
            return await OnGetAddressPanelAsync();
        }
        private void ClearNonMatchingFieldErrors(Func<string, bool> predicate)
        {
            var keysToRemove = ModelState
                .Where(field => field.Value.ValidationState == Microsoft.AspNetCore.Mvc.ModelBinding.ModelValidationState.Invalid)
                .Where(field => !predicate(field.Key))
                .Select(field => field.Key)
                .ToList();

            foreach (var key in keysToRemove)
            {
                ModelState.Remove(key);
            }
        }
    }
}
