using Core.Abstracts.IServices;
using Core.Concretes.DTOs;
using Core.Concretes.Entities;
using Data.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Utils.UnitOfWorks;

namespace Business.Services
{
    public class StoreService : IStoreService
    {
        private readonly IUnitOfWork<ShopContext> unitOfWork;

        public StoreService(IUnitOfWork<ShopContext> unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<ProductDetailDto?> GetProductAsync(string slug)
        {
            var repo = unitOfWork.GetRepository<Product>();
            var p = await repo.Query()
                                    .Include("Brand")
                                    .Include("Category")
                                    .Include("Images")
                                    .Include("Reviews")
                                    .Include("Store")
                                    .FirstOrDefaultAsync(p => p.Slug == slug);

            if (p != null)
            {
                return new ProductDetailDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    Slug = p.Slug,
                    CoverImageUrl = p.Images.OrderBy(i => i.DisplayOrder).FirstOrDefault()?.ImageUrl,
                    Brand = p.Brand.Name,
                    Category = p.Category.Name,
                    Store = p.Store.StoreName,
                    Description = p.Description,
                    Sku = p.Sku,
                    StockQuantity = p.StockQuantity,
                    Features = p.Features.OrderBy(f => f.DisplayOrder).ToDictionary(f => f.Name, f => f.Value),
                    Images = p.Images.OrderBy(i => i.DisplayOrder).Select(i => i.ImageUrl),
                    Rating = (int)p.Reviews.Average(r => r.Star),
                    ReviewCount = p.Reviews.Count
                };
            }
            return null;
        }

        public IEnumerable<ProductListItemDto> GetProducts()
        {
            var repo = unitOfWork.GetRepository<Product>();
            var products = repo.Query()
                               .Include("Brand")
                               .Include("Category")
                               .Include("Images")
                               .Include("Reviews")
                               .Include("Store")
                               .ToList();

            return products.Select(p => new ProductListItemDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                StockStatus = p.StockQuantity > 0,
                Slug = p.Slug,
                CoverImageUrl = p.Images.OrderBy(i => i.DisplayOrder).FirstOrDefault()?.ImageUrl,
                Brand = p.Brand.Name,
                Category = p.Category.Name,
                Store = p.Store.StoreName
            });
        }
    }
}
