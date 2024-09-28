using GenericRepository;
using System;
using System.Collections.Generic;

namespace ShoeStore_Api.Models
{
    public partial class Variant : IEntity<string>
    {
        public Variant()
        {
            VariantOptions = new HashSet<VariantOption>();
        }

        public string? ProductId { get; set; }
        public string? VariantName { get; set; }
        public string VariantId { get; set; } = null!;

        public virtual Product? Product { get; set; }
        public virtual ICollection<VariantOption> VariantOptions { get; set; }
    }
}
