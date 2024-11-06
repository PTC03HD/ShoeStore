using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoeStore_Api.Models.IActionResult.Brand;
using ShoeStore_Api.Models.IActionResult.Categories;
using ShoeStore_Api.Models.IActionResult.Products;
using ShoeStore_View.Services.CallApi;
using System.Text.Encodings.Web;
using System.Net;
using System.ComponentModel.DataAnnotations;

namespace ShoeStore_View.Pages.Products
{
    public class ProductsModel : PageModel
    {
		public IList<ProductRespone> Products { get; set; } = new List<ProductRespone>();
		public IList<BrandResponse> Brands{ get; set; } = new List<BrandResponse>();
		public IList<CategoryResponse> Categories{ get; set; } = new List<CategoryResponse>();
		public ProPagination Input { get; set; } = new ProPagination();
		public IProductServices productServices { get; set; }
		public IBrandServices brandServices { get; set; }
		public ICategoryServices categoryServices { get; set; }
		public ProductsModel(IProductServices productServices, IBrandServices brandServices, ICategoryServices categoryServices)
		{
			this.productServices = productServices;
			this.brandServices = brandServices;
			this.categoryServices = categoryServices;
		}

		public class ProPagination
		{
			public int pageNumber { get; set; } = 1;
			public int pageCount { get; set; }
			public int pageSize { get; set; } = 12;
			public string? BrandName { get; set; }
			public string? CategoryName { get; set; }
			public string? searchKeyword { get; set; }
			public string? sortOrder { get; set; }
			[Range(0, double.MaxValue, ErrorMessage = "Price must be a positive value.")]
			public decimal? minPrice { get; set; }
			[Range(0, double.MaxValue, ErrorMessage = "Price must be a positive value.")]
			public decimal? maxPrice { get; set; }
		}

		public async Task OnGetAsync(int? pageNum, int? pageSize, string brandName, string categoryName, string searchKeyword, string sortOrder, string minPrice, string maxPrice)
		{
			sortOrder = sortOrder ?? "date+";
			var filter = new FilterProductModel
			{
				PageNumber = pageNum ?? Input.pageNumber,
				PageSize = pageSize ?? Input.pageSize,
				BrandName = brandName,
				CategoryName = categoryName,
				Keyword = searchKeyword,
				sortOrder = sortOrder,
				minPrice = decimal.TryParse(minPrice, out var decimalMinPrice) ? decimalMinPrice : 0,
				maxPrice = decimal.TryParse(maxPrice, out var decimalMaxPrice) ? decimalMaxPrice : decimal.MaxValue
			};
			var productResponse = await productServices.getAllAsync(filter);
			var brandResponse = await brandServices.getAllAsync();
			var categoryRespone = await categoryServices.getAllAsync();
			if(brandResponse != null && brandResponse.IsSuccessStatusCode)
			{
				Brands = brandResponse.Content.ToList();
				Input.BrandName = brandName;
			}
			if (categoryRespone != null && categoryRespone.IsSuccessStatusCode)
			{
				Categories = categoryRespone.Content.ToList();
				Input.CategoryName = categoryName;
			}
			if (productResponse != null && productResponse.IsSuccessStatusCode)
			{
				Products = productResponse.Content.products.ToList();
				Input.pageCount = productResponse.Content.Total;
				Input.pageNumber = filter.PageNumber;
				Input.pageSize = filter.PageSize;
				Input.searchKeyword = searchKeyword;
				Input.minPrice = decimalMinPrice==0 ? 0 : decimalMinPrice;
				Input.maxPrice = decimalMaxPrice==0 ? decimal.MaxValue : decimalMaxPrice;
				Input.sortOrder = sortOrder.ToLower().Equals("date+")? WebUtility.UrlEncode("date+"): WebUtility.UrlEncode("date-");
			}
		}
	}
}