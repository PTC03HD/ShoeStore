using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ShoeStore_Api.Models.IActionResult.Products
{

    [Serializable]
    public class VariantOptionRespone
    {
        public string? VariantOptionId { get; set; } = null!;
        public string? VariantId { get; set; }
        public string? Option { get; set; }
        public bool? Status { get; set; }
        public bool? isDelete { get; set; }
    }
}
