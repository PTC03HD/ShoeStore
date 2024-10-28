using GenericRepository;
using System;
using System.Collections.Generic;

namespace ShoeStore_Api.Models.Tables
{
    public partial class ProductItem : IEntity<string>
    {
        public ProductItem()
        {
            BillItems = new HashSet<BillItem>();
            VariantOptions = new HashSet<VariantOption>();
        }

        public string? ProductId { get; set; }
        public string? Sku { get; set; }
        public int? StockQuantity { get; set; }
        public string? VariantImg { get; set; }
        public double? ProductPrice { get; set; }
        public string ProductItemId { get; set; } = null!;
        public bool IsDelete { get; set; }

        public virtual Product? Product { get; set; }
        public virtual ICollection<BillItem> BillItems { get; set; }

        public virtual ICollection<VariantOption> VariantOptions { get; set; }
    }
}
