using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoeStore_Api.Models.IActionResult.Brand;
using ShoeStore_Api.Models.IActionResult.Categories;
using ShoeStore_Api.Models.Tables;
using ShoeStore_Api.Services.Brands;
using ShoeStore_View.Services.CallApi;

namespace ShoeStore_View.Pages.Admin.Manage.Categories
{
    public class CategoryManageModel : PageModel
    {
        [BindProperty]
        public CreateCategoryModel createCategory { get; set; }
        [BindProperty]
        public UpdateCategoryModel updateCategory { get; set; }

        [BindProperty]
        public string CategoryId { get; set; }
        [BindProperty]
        public string Action { get; set; }
        public string ErrorMes { get; set; }
        public class CreateCategoryModel
        {
            public string Name { get; set; }
            public string ParentId { get; set; }
        }
        public class UpdateCategoryModel
        {
            public string Name { get; set; }
            public string Id { get; set; }
            public string ParentId { get; set; }
        }
        public List<CategoryResponse> RootResponses { get; set; } = new List<CategoryResponse>();
        public List<CategoryResponse> ChildResponses { get; set; } = new List<CategoryResponse>();
        public ShoeStore_View.Services.CallApi.ICategoryServices categoryServices { get; set; }
        public CategoryManageModel(ShoeStore_View.Services.CallApi.ICategoryServices categoryServices)
        {
            this.categoryServices = categoryServices;
        }
        public async Task<IActionResult> OnGetAsync()
        {

            var respone = await categoryServices.getAllAsync();
            if (respone.IsSuccessStatusCode)
            {
                RootResponses = respone.Content.Where(x=>x.ParentId==null).ToList();
                ChildResponses = respone.Content.Where(x=>x.ParentId!=null).ToList();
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
                    var responseInsert = await categoryServices.CreateCategoryAsync(new ShoeStore_Api.Models.IActionResult.Categories.CreateCategoryModel
                    {
                        Name = createCategory.Name,
                    });

                    if (!responseInsert.IsSuccessStatusCode && responseInsert.Error.Content != null)
                    {
                        ErrorMes = responseInsert.Error.Content;
                    }
                    else
                    {
                        ErrorMes = "Insert success!";
                    }
                    break;
                case "InsertSub":
                    var responseInsertSub = await categoryServices.CreateCategoryAsync(new ShoeStore_Api.Models.IActionResult.Categories.CreateCategoryModel
                    {
                        Name = createCategory.Name,
                        ParentId = createCategory.ParentId,
                    });

                    if (!responseInsertSub.IsSuccessStatusCode && responseInsertSub.Error.Content != null)
                    {
                        ErrorMes = responseInsertSub.Error.Content;
                    }
                    else
                    {
                        ErrorMes = "Insert success!";
                    }
                    break;
                case "Delete":
                    var responseDelete = await categoryServices.DeleteCategoryAsync(CategoryId);

                    if (!responseDelete.IsSuccessStatusCode && responseDelete.Error?.Content != null)
                    {
                        ErrorMes = responseDelete.Error.Content;
                    }
                    else
                    {
                        ErrorMes = "Delete success!";
                    }
                    break;
                case "Update":
                    var responseUpdate = await categoryServices.UpdateCategoryAsync(new ShoeStore_Api.Models.IActionResult.Categories.UpdateCategoryModel
                    {
                        Id = updateCategory.Id,
                        Name = updateCategory.Name
                    });

                    if (!responseUpdate.IsSuccessStatusCode && responseUpdate.Error.Content != null)
                    {
                        ErrorMes = responseUpdate.Error.Content;
                    }
                    else
                    {
                        ErrorMes = "Update success!";
                    }
                    break;
                default:
                    break;
            }

            return await OnGetAsync();
        }
    }
}
