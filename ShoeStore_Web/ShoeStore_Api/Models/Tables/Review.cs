using GenericRepository;
using System;
using System.Collections.Generic;

namespace ShoeStore_Api.Models.Tables
{
    public partial class Review : IEntity<string>
    {
        public string ReviewId { get; set; } = null!;
        public string? ProductId { get; set; }
        public string? UserId { get; set; }
        public int? Rating { get; set; }
        public string? ReviewContent { get; set; }
        public bool IsDelete { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }

        public virtual Product? Product { get; set; }
        public virtual User? User { get; set; }
    }
}
