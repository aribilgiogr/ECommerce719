using Core.Concretes.DTOs;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using Utils.Models;

namespace Core.Abstracts.IServices
{
    public interface ISalesService
    {
        Task<IEnumerable<CartItemDto>> GetCurrentCartAsync(ClaimsPrincipal user);
        Task<Reply> UpsertCartItemAsync(ClaimsPrincipal user, UpsertCartItemDto dto);
        Task<Reply> RemoveFromCartAsync(ClaimsPrincipal user, string productId);
    }
}
