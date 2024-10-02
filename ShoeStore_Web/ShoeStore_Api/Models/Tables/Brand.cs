using GenericRepository;
using ShoeStore_Api.Models.Tables;
using System;
using System.Collections.Generic;

namespace ShoeStore_Api.Models
{
    public partial class Brand : IEntity<string>
    {
        public Brand()
        {
            Products = new HashSet<Product>();
        }

        public string BrandId { get; set; } = null!;
        public string? BrandName { get; set; }

        public virtual ICollection<Product> Products { get; set; }
    }
}
