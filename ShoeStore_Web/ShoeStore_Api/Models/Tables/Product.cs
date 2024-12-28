using GenericRepository;
using System;
using System.Collections.Generic;

namespace ShoeStore_Api.Models.Tables
{
    public partial class Product : IEntity<string>
    {
        public Product()
        {
            ProductItems = new HashSet<ProductItem>();
            Reviews = new HashSet<Review>();
            Variants = new HashSet<Variant>();
        }

        public string CategoryId { get; set; } = null!;
        public string BrandId { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public string ProductDescription { get; set; } = null!;
        public string ProductId { get; set; } = null!;
        public DateTime? CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public bool IsDelete { get; set; }
        public string? ProductImages { get; set; }

        public virtual Brand Brand { get; set; } = null!;
        public virtual Category Category { get; set; } = null!;
        public virtual ICollection<ProductItem> ProductItems { get; set; }
        public virtual ICollection<Review> Reviews { get; set; }
        public virtual ICollection<Variant> Variants { get; set; }

        public void AddVariant(Variant variant)
        {
            Variants.Add(variant);
        }

        public void RemoveVariant(Variant variant)
        {
            Variants.Remove(variant);
        }
    }
}
