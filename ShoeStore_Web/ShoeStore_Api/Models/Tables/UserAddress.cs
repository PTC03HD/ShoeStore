using GenericRepository;
using System;
using System.Collections.Generic;

namespace ShoeStore_Api.Models.Tables
{
    public partial class UserAddress : IEntity<string>
    {
        public string? UserId { get; set; }
        public string? AddressId { get; set; }
        public bool? IsDefault { get; set; }

        public virtual Address? Address { get; set; }
        public virtual User? User { get; set; }
    }
}
