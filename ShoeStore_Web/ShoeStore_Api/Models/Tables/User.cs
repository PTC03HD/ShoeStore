using GenericRepository;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace ShoeStore_Api.Models.Tables
{
    public partial class User : IEntity<string>
    {
        public User()
        {
            Addresses = new HashSet<Address>();
            Bills = new HashSet<Bill>();
            Reviews = new HashSet<Review>();
        }

        public string UserPassword { get; set; } = null!;
        public bool IsDelete { get; set; }
        public string Username { get; set; } = null!;
        public DateTime CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }
        public string? UserPicture { get; set; }
        public string UserEmail { get; set; } = null!;
        public bool IsAdmin { get; set; }
        public string UserId { get; set; } = null!;
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }
        public bool IsActivate { get; set; }
        public string? Fullname { get; set; }
        public string? Phonenumber { get; set; }
        public string? Gender { get; set; }
        public DateTime? Dob { get; set; }

        public virtual ICollection<Address> Addresses { get; set; }
        public virtual ICollection<Bill> Bills { get; set; }
        public virtual ICollection<Review> Reviews { get; set; }
    }
}
