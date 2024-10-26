using GenericRepository;
using ShoeStore_Api.Models.Tables;
using System;
using System.Collections.Generic;

namespace ShoeStore_Api.Models.Tables
{
    public partial class Bill : IEntity<string>
    {
        public Bill()
        {
            BillItems = new HashSet<BillItem>();
        }

        public string BillId { get; set; } = null!;
        public DateTime? CreateDate { get; set; }
        public DateTime? OrderDate { get; set; }
        public string? PaymentMethod { get; set; }
        public string? ShippingMethod { get; set; }
        public string? Status { get; set; }
        public double? TotalPrice { get; set; }
        public string? UserId { get; set; }
        public bool? Paid { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string? DiscountCode { get; set; }
        public bool IsDelete { get; set; }

        public virtual Discount? DiscountCodeNavigation { get; set; }
        public virtual User? User { get; set; }
        public virtual ICollection<BillItem> BillItems { get; set; }
    }
}
