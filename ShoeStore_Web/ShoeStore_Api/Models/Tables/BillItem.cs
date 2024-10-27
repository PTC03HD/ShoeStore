using GenericRepository;
using ShoeStore_Api.Models.Tables;
using System;
using System.Collections.Generic;

namespace ShoeStore_Api.Models.Tables
{
    public partial class BillItem : IEntity<string>
    {
        public string BillItemId { get; set; } = null!;
        public string? BillId { get; set; }
        public string? ProductItemId { get; set; }
        public int? OrderQuantity { get; set; }
        public double? Price { get; set; }
        public DateTime? ShipDate { get; set; }
        public bool IsDelete { get; set; }

        public virtual Bill? Bill { get; set; }
        public virtual ProductItem? ProductItem { get; set; }
    }
}
