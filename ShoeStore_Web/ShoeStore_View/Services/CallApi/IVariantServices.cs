using Refit;
using ShoeStore_Api.Models.IActionResult.Products;
using ShoeStore_View.Model.Respone.Auth;

namespace ShoeStore_View.Services.CallApi
{
    public interface IVariantServices
    {
        [Get("/Variant")]
        public Task<ApiResponse<IList<VariantRespone>>> getVariantByProductIdAsync([Query]string productId);
        [Post("/Variant/Create")]
        public Task<ApiResponse<MessageRespone>> CreateVariantAsync([Body]InputVariantModel createVariant);
        [Post("/Variant/Update")]
        public Task<ApiResponse<MessageRespone>> UpdateVariantAsync([Body]InputVariantModel createVariant);
        [Post("/Variant/Delete")]
        public Task<ApiResponse<MessageRespone>> DeleteVariantAsync([Body]string variantId);
    }
}
