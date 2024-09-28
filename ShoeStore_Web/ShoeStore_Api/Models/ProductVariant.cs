using GenericRepository;
using System;
using System.Collections.Generic;

namespace ShoeStore_Api.Models
{
    public partial class ProductVariant : IEntity<string>
    {
        public int? VariantOptionId { get; set; }
        public string? ProductItemId { get; set; }

        public virtual ProductItem? ProductItem { get; set; }
        public virtual VariantOption? VariantOption { get; set; }
    }
}
