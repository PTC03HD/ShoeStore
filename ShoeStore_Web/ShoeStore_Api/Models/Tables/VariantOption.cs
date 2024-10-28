using GenericRepository;
using System;
using System.Collections.Generic;

namespace ShoeStore_Api.Models.Tables
{
    public partial class VariantOption : IEntity<string>
    {
        public VariantOption()
        {
            ProductItems = new HashSet<ProductItem>();
        }

        public string VariantOptionId { get; set; } = null!;
        public string? VariantId { get; set; }
        public string? Option { get; set; }
        public bool? Status { get; set; }
        public bool IsDelete { get; set; }

        public virtual Variant? Variant { get; set; }

        public virtual ICollection<ProductItem> ProductItems { get; set; }
    }
}
