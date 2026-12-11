using Core.Concretes.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Contexts
{
    public class ShopContext : IdentityDbContext<AppUser, IdentityRole, string>
    {
        public ShopContext(DbContextOptions<ShopContext> options) : base(options)
        {

        }

        // Kullanıcı ve Profil Modelleri
        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<Store> Stores { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<AppUser>()
                   .Navigation(u => u.StoreProfile)
                   .AutoInclude();

            builder.Entity<AppUser>()
                   .Navigation(u => u.CustomerProfile)
                   .AutoInclude();
        }
    }
}
