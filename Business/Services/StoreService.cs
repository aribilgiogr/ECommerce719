using Core.Abstracts.IServices;
using Core.Concretes.DTOs;
using Core.Concretes.Entities;
using Data.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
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
                    CoverImageUrl = p.Images.Count > 0 ? p.Images.OrderBy(i => i.DisplayOrder).FirstOrDefault()?.ImageUrl : null,
                    Brand = p.Brand.Name,
                    BrandId = p.BrandId,
                    Category = p.Category.Name,
                    CategoryId = p.CategoryId,
                    Store = p.Store.StoreName,
                    Description = p.Description,
                    Sku = p.Sku,
                    StockQuantity = p.StockQuantity,
                    Features = p.Features.Count > 0 ? p.Features.OrderBy(f => f.DisplayOrder).ToDictionary(f => f.Name, f => f.Value) : [],
                    Images = p.Images.Count > 0 ? p.Images.OrderBy(i => i.DisplayOrder).Select(i => i.ImageUrl) : [],
                    Rating = p.Reviews.Count > 0 ? (int)p.Reviews.Average(r => r.Star) : 0,
                    ReviewCount = p.Reviews.Count
                };
            }
            return null;
        }

        public IEnumerable<ProductListItemDto> GetProducts()
        {
            return getProductList(_ => true);
        }

        public IEnumerable<ProductListItemDto> GetProductsByBrand(string id)
        {
            return getProductList(p => p.BrandId == id);
        }

        public IEnumerable<ProductListItemDto> GetProductsByCategory(string id)
        {
            return getProductList(p => p.CategoryId == id);
        }

        private IEnumerable<ProductListItemDto> getProductList(Expression<Func<Product, bool>> where, bool inSale = true)
        {
            var repo = unitOfWork.GetRepository<Product>();
            var products = repo.Query()
                               .Where(inSale ? p => p.Active : _ => true)
                               .Where(where)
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
