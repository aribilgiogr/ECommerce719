using Core.Concretes.DTOs;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using Utils.Models;

namespace Core.Abstracts.IServices
{
    public interface IAuthService
    {
        Task<Reply> LoginAsync(LoginDto dto);
        Task<Reply> RegisterCustomerAsync(RegisterCustomerDto dto);
        Task<Reply> RegisterStoreAsync(RegisterStoreDto dto);
        Task LogoutAsync();
        Task<ProfileDto?> GetProfileAsync(ClaimsPrincipal User);
    }
}
