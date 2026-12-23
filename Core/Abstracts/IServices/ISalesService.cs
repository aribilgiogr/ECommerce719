using Core.Concretes.DTOs;
using System.Security.Claims;
using Utils.Models;

namespace Core.Abstracts.IServices
{
    public interface ISalesService
    {
        Task<IEnumerable<CartItemDto>> GetCurrentCartAsync(ClaimsPrincipal user);
        Task<Reply> UpsertCartItemAsync(ClaimsPrincipal user, UpsertCartItemDto dto);
        Task<Reply> RemoveFromCartAsync(ClaimsPrincipal user, string productId);
        Task<Reply> CheckOutAsync(ClaimsPrincipal user);
        Task<IEnumerable<OrderDto>> GetOrdersAsync(ClaimsPrincipal user);
    }
}
