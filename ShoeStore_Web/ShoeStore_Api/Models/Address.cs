using GenericRepository;
using System;
using System.Collections.Generic;

namespace ShoeStore_Api.Models
{
    public partial class Address : IEntity<string>
    {
        public string PhoneNumber { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Province { get; set; } = null!;
        public string City { get; set; } = null!;
        public string District { get; set; } = null!;
        public string Ward { get; set; } = null!;
        public string Country { get; set; } = null!;
        public string ZipCode { get; set; } = null!;
        public string AddressId { get; set; } = null!;
    }
}
