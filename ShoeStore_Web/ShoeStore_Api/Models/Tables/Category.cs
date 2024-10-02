using GenericRepository;
using ShoeStore_Api.Models.Tables;
using System;
using System.Collections.Generic;

namespace ShoeStore_Api.Models
{
    public partial class Category : IEntity<string>
    {
        public Category()
        {
            Products = new HashSet<Product>();
        }

        public string CategoryId { get; set; } = null!;
        public string? CategoryName { get; set; }

        public virtual ICollection<Product> Products { get; set; }
    }
}
