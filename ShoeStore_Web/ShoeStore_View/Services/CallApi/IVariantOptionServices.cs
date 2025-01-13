using Refit;
using ShoeStore_Api.Models.IActionResult.Products;
using ShoeStore_View.Model.Respone.Auth;

namespace ShoeStore_View.Services.CallApi
{
    public interface IVariantOptionServices
    {
        [Get("/VariantOption")]
        public Task<ApiResponse<IList<VariantOptionRespone>>> getVariantOptionByVariantIdAsync([Query] string variantId);
        [Post("/VariantOption/Create")]
        public Task<ApiResponse<MessageRespone>> createVariantOptionAsync([Body]InputVariantOptionModel createVariantOption);
        [Post("/VariantOption/Update")]
        public Task<ApiResponse<MessageRespone>> updateVariantOptionAsync([Body] InputVariantOptionModel createVariantOption);
        [Post("/VariantOption/Delete")]
        public Task<ApiResponse<MessageRespone>> deleteVariantOptionAsync([Body] string variantOptionId);

    }
}
