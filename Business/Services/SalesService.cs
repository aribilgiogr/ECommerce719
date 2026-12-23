using Core.Abstracts.IServices;
using Core.Concretes.DTOs;
using Core.Concretes.Entities;
using Data.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using Utils.Models;
using Utils.UnitOfWorks;

namespace Business.Services
{
    public class SalesService : ISalesService
    {
        private readonly IUnitOfWork<ShopContext> unitOfWork;

        public SalesService(IUnitOfWork<ShopContext> unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        private async Task<Cart> GetCurrentCart(ClaimsPrincipal user)
        {
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId != null)
            {
                var repo = unitOfWork.GetRepository<Customer>();
                var customer = repo.Query().FirstOrDefault(c => c.AppUserId == userId);
                if (customer != null)
                {
                    var cartRepo = unitOfWork.GetRepository<Cart>();
                    var cart = cartRepo.Query()
                                       //.Include("Items.Product.Images")
                                       .Include(c => c.Items)
                                       .ThenInclude(ci => ci.Product)
                                       .ThenInclude(p => p.Images)
                                       .FirstOrDefault(c => c.CustomerId == customer.Id && c.Active);
                    if (cart != null)
                    {
                        return cart;
                    }
                    else
                    {
                        cart = new Cart() { CustomerId = customer.Id };
                        await cartRepo.CreateAsync(cart);
                        var result = await unitOfWork.CommitAsync();
                        if (result.IsSuccess)
                        {
                            return cart;
                        }
                    }
                }
            }
            throw new ArgumentException();
        }

        public async Task<IEnumerable<CartItemDto>> GetCurrentCartAsync(ClaimsPrincipal user)
        {
            var cart = await GetCurrentCart(user);
            if (cart.Items.Any())
            {
                return cart.Items.Select(c => new CartItemDto
                {
                    ProductId = c.ProductId,
                    Price = c.Product.Price,
                    ProductName = c.Product.Name,
                    Quantity = c.Quantity,
                    CoverImageUrl = c.Product.Images.Count > 0 ? c.Product.Images.OrderBy(i => i.DisplayOrder).FirstOrDefault()?.ImageUrl : null,
                });
            }
            return [];
        }

        public async Task<Reply> RemoveFromCartAsync(ClaimsPrincipal user, string productId)
        {
            var cart = await GetCurrentCart(user);
            var repo = unitOfWork.GetRepository<CartItem>();
            var item = await repo.Query().FirstOrDefaultAsync(c => c.ProductId == productId && c.CartId == cart.Id);
            if (item != null)
            {
                repo.Delete(item);
                return await unitOfWork.CommitAsync();
            }
            return Reply.Fail("Ürün bulunamadı!");
        }

        public async Task<Reply> UpsertCartItemAsync(ClaimsPrincipal user, UpsertCartItemDto dto)
        {
            if (await unitOfWork.GetRepository<Product>().AnyAsync(p => p.Id == dto.ProductId))
            {
                var cart = await GetCurrentCart(user);
                var repo = unitOfWork.GetRepository<CartItem>();
                var item = cart.Items.FirstOrDefault(c => c.ProductId == dto.ProductId);
                if (item != null)
                {
                    item.Quantity += dto.Quantity;
                    if (item.Quantity < 1)
                    {
                        item.Quantity = 1;
                    }
                    repo.Update(item);
                }
                else
                {
                    item = new CartItem
                    {
                        CartId = cart.Id,
                        ProductId = dto.ProductId,
                        Quantity = dto.Quantity
                    };
                    await repo.CreateAsync(item);
                }
                return await unitOfWork.CommitAsync();
            }
            return Reply.Fail("Ürün bulunamadı!");
        }

        public async Task<Reply> CheckOutAsync(ClaimsPrincipal user)
        {
            var cart = await GetCurrentCart(user);
            if (cart.Items.Count != 0)
            {
                var order = new Order
                {
                    CustomerId = cart.CustomerId,
                    Items = cart.Items.Select(c => new OrderItem
                    {
                        ProductId = c.ProductId,
                        UnitPrice = c.Product.Price,
                        Quantity = c.Quantity
                    }).ToList()
                };
                var repo = unitOfWork.GetRepository<Order>();
                await repo.CreateAsync(order);

                var cartRepo = unitOfWork.GetRepository<Cart>();
                cart.Active = false;
                cartRepo.Update(cart);

                return await unitOfWork.CommitAsync();
            }
            return Reply.Fail();
        }

        public async Task<IEnumerable<OrderDto>> GetOrdersAsync(ClaimsPrincipal user)
        {
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId != null)
            {
                var repo = unitOfWork.GetRepository<Customer>();
                var customer = await repo.Query().FirstOrDefaultAsync(c => c.AppUserId == userId);
                if (customer != null)
                {
                    var orderRepo = unitOfWork.GetRepository<Order>();
                    var orders = await orderRepo.Query()
                                                .Include(o => o.Items)
                                                .ThenInclude(i => i.Product)
                                                .Where(o => o.CustomerId == customer.Id)
                                                .ToListAsync();

                    return orders.Select(o => new OrderDto
                    {
                        OrderId = o.Id,
                        OrderedAt = o.CreatedAt,
                        Items = o.Items.Select(i => new OrderItemDto
                        {
                            ProductName = i.Product.Name,
                            Quantity = i.Quantity,
                            UnitPrice = i.UnitPrice,
                        }),
                        Status = o.Status
                    });
                }
            }
            return [];
        }
    }
}
