using GenericRepository;
using System;
using System.Collections.Generic;

namespace ShoeStore_Api.Models.Tables
{
    public partial class ProductDiscount : IEntity<string>
    {
        public string? ProductId { get; set; }
        public string? DiscountId { get; set; }

        public virtual Discount? Discount { get; set; }
        public virtual Product? Product { get; set; }
    }
}
