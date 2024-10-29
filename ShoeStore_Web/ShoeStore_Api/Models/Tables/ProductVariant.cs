using GenericRepository;
using System;
using System.Collections.Generic;

namespace ShoeStore_Api.Models.Tables
{
    public partial class ProductVariant : IEntity<object>
    {
        public string VariantOptionId { get; set; } = null!;
        public string ProductItemId { get; set; } = null!;

        public virtual ProductItem ProductItem { get; set; } = null!;
        public virtual VariantOption VariantOption { get; set; } = null!;
    }
}
