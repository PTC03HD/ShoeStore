using System;
using System.Collections.Generic;

namespace ShoeStore_Api.Models.Tables
{
    public partial class MssqlTemporalHistoryFor1141579105
    {
        public int ProductItemId { get; set; }
        public string? ProductId { get; set; }
        public string? Sku { get; set; }
        public int? StockQuantity { get; set; }
        public string? VariantImg { get; set; }
        public double? ProductPrice { get; set; }
        public DateTime SysStartTime { get; set; }
        public DateTime SysEndTime { get; set; }
    }
}
