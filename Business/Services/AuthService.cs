using Core.Abstracts.IServices;
using Core.Concretes.DTOs;
using Core.Concretes.Entities;
using Core.Concretes.Enums;
using Data.Contexts;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using Utils.Extensions;
using Utils.Models;
using Utils.UnitOfWorks;

namespace Business.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork<ShopContext> unitOfWork;
        private readonly UserManager<AppUser> userManager;
        private readonly SignInManager<AppUser> signInManager;
        private readonly ISalesService salesService;

        public AuthService(IUnitOfWork<ShopContext> unitOfWork, SignInManager<AppUser> signInManager, UserManager<AppUser> userManager, ISalesService salesService)
        {
            this.unitOfWork = unitOfWork;
            this.signInManager = signInManager;
            this.userManager = userManager;
            this.salesService = salesService;
        }

        public async Task<ProfileDto?> GetProfileAsync(ClaimsPrincipal User)
        {
            if (signInManager.IsSignedIn(User))
            {
                var appUser = await userManager.GetUserAsync(User);
                if (appUser != null)
                {
                    var profile = new ProfileDto
                    {
                        Id = appUser.Id,
                        Email = appUser.Email ?? string.Empty,
                        MetaData = new() { ["Role"] = appUser.Type.GetDisplayName<MemberType>() }
                    };

                    switch (appUser.Type)
                    {
                        case MemberType.Admin:
                            profile.DisplayName = appUser.Email ?? string.Empty;
                            break;
                        case MemberType.Customer:
                            profile.DisplayName = $"{appUser.CustomerProfile?.FirstName} {appUser.CustomerProfile?.LastName}";
                            profile.MetaData.Add("Cart", await salesService.GetCurrentCartAsync(User));
                            profile.MetaData.Add("Orders", await salesService.GetOrdersAsync(User));
                            break;
                        case MemberType.StoreOwner:
                            profile.DisplayName = appUser.StoreProfile?.StoreName ?? string.Empty;
                            profile.MetaData.Add("ProductCount", appUser.StoreProfile?.Products.Count ?? 0);
                            break;
                    }
                    return profile;
                }
            }
            return null;
        }

        public async Task<Reply> LoginAsync(LoginDto dto)
        {
            var result = await signInManager.PasswordSignInAsync(dto.Email, dto.Password, dto.RememberMe, false);
            if (result.Succeeded)
            {
                return Reply.Success();
            }
            else
            {
                return Reply.Fail("Geçersiz e-posta adresi veya şifre!");
            }
        }

        public async Task LogoutAsync()
        {
            await signInManager.SignOutAsync();
        }

        public async Task<Reply> RegisterCustomerAsync(RegisterCustomerDto dto)
        {
            var user = new AppUser
            {
                Email = dto.Email,
                UserName = dto.Email,
                Type = MemberType.Customer,
                CustomerProfile = new Customer
                {
                    FirstName = dto.FirstName,
                    LastName = dto.LastName
                }
            };
            var result = await userManager.CreateAsync(user, dto.Password);
            if (result.Succeeded)
            {
                return Reply.Success();
            }
            return Reply.Fail(result.Errors.Select(err => err.Description));
        }

        public async Task<Reply> RegisterStoreAsync(RegisterStoreDto dto)
        {
            var user = new AppUser
            {
                Email = dto.Email,
                UserName = dto.Email,
                Type = MemberType.StoreOwner,
                StoreProfile = new Store
                {
                    StoreName = dto.StoreName,
                    TaxNumber = dto.TaxNumber,
                    TaxOffice = dto.TaxOffice,
                    ContactEmail = dto.ContactEmail,
                    ContactPhone = dto.ContactPhone,
                    CommissionRate = 0
                }
            };
            var result = await userManager.CreateAsync(user, dto.Password);
            if (result.Succeeded)
            {
                return Reply.Success();
            }
            return Reply.Fail(result.Errors.Select(err => err.Description));
        }
    }
}
