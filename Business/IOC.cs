using Business.Services;
using Core.Abstracts.IServices;
using Core.Concretes.Entities;
using Data.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Utils.Extensions;

namespace Business
{
    public static class IOC
    {
        public static IServiceCollection AddBusiness(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ShopContext>(opt => opt.UseSqlite(configuration.GetConnectionString("shop")));

            services.AddIdentity<AppUser, IdentityRole>()
                    .AddEntityFrameworkStores<ShopContext>()
                    .AddDefaultTokenProviders();

            services.AddUnitOfWork();

            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IStoreService, StoreService>();
            services.AddScoped<ISalesService, SalesService>();
            return services;
        }
    }
}
