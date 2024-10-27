using GenericRepository;
using System;
using System.Collections.Generic;

namespace ShoeStore_Api.Models.Tables
{
    public partial class Discount : IEntity<string>
    {
        public Discount()
        {
            Bills = new HashSet<Bill>();
        }

        public string DiscountId { get; set; } = null!;
        public string? DiscountDescription { get; set; }
        public int DiscountValue { get; set; }
        public string? DiscountUnit { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string DiscountCode { get; set; } = null!;
        public int? MinOrderValue { get; set; }
        public int? MaxDiscountAmount { get; set; }
        public bool IsDelete { get; set; }

        public virtual ICollection<Bill> Bills { get; set; }
    }
}
