using Core.Concretes.Enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Concretes.Entities
{
    public class AppUser : IdentityUser
    {
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool Active { get; set; } = true;
        public MemberType Type { get; set; }

        public virtual Customer? CustomerProfile { get; set; }
        public virtual Store? StoreProfile { get; set; }
    }
}
