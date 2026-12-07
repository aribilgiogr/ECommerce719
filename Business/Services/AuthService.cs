using Core.Abstracts.IServices;
using Core.Concretes.DTOs;
using Core.Concretes.Entities;
using Core.Concretes.Enums;
using Data.Contexts;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;
using Utils.Models;
using Utils.UnitOfWorks;

namespace Business.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork<ShopContext> unitOfWork;
        private readonly UserManager<AppUser> userManager;
        private readonly SignInManager<AppUser> signInManager;

        public AuthService(IUnitOfWork<ShopContext> unitOfWork, SignInManager<AppUser> signInManager, UserManager<AppUser> userManager)
        {
            this.unitOfWork = unitOfWork;
            this.signInManager = signInManager;
            this.userManager = userManager;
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

        public async Task<Reply> RegisterAdminAsync(RegisterAdminDto dto)
        {
            var user = new AppUser
            {
                Email = dto.Email,
                UserName = dto.Email,
                Type = MemberType.Admin
            };
            var result = await userManager.CreateAsync(user, dto.Password);
            if (result.Succeeded)
            {
                return Reply.Success();
            }
            return Reply.Fail(result.Errors.Select(err => err.Description));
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
                Type = MemberType.Customer,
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
