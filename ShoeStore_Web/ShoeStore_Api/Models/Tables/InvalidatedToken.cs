using GenericRepository;
using System;
using System.Collections.Generic;

namespace ShoeStore_Api.Models.Tables
{
    public partial class InvalidatedToken : IEntity<string>
    {
        public string TokenId { get; set; } = null!;
        public DateTime? ExpiryTime { get; set; }
    }
}
