using Core.Abstracts.IServices;
using Core.Concretes.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UI.Web.Models;

namespace UI.Web.Controllers
{
    public class ShopController : Controller
    {
        private readonly IStoreService storeService;
        private readonly ISalesService salesService;

        public ShopController(IStoreService storeService, ISalesService salesService)
        {
            this.storeService = storeService;
            this.salesService = salesService;
        }

        public IActionResult Index()
        {
            return View(storeService.GetProducts());
        }

        public async Task<IActionResult> Details(string slug) {
            var detail = await storeService.GetProductAsync(slug);
            if (detail != null)
            {
                var model = new ProductDetailViewModel
                {
                    Detail = detail,
                    CategoryProducts = storeService.GetProductsByCategory(detail.CategoryId)
                                                   .SkipWhile(p => p.Slug == slug)
                                                   .Take(3),
                    BrandProducts = storeService.GetProductsByBrand(detail.BrandId)
                                                .SkipWhile(p => p.Slug == slug)
                                                .Take(3)
                };
                return View(model);
            }
            return NotFound();
        }

        [HttpPost, Authorize]
        public async Task<IActionResult> Upsert(string productId, int quantity = 1)
        {
            var result = await salesService.UpsertCartItemAsync(User, new UpsertCartItemDto
            {
                ProductId = productId,
                Quantity = quantity
            });
            if (!result.IsSuccess)
            {
                TempData["Errors"] = result.Errors;
            }
            return RedirectToAction("cart");
        }

        [HttpPost, Authorize]
        public async Task<IActionResult> RemoveFromCart(string productId)
        {
            var result = await salesService.RemoveFromCartAsync(User, productId);
            if (!result.IsSuccess)
            {
                TempData["Errors"] = result.Errors;
            }
            return RedirectToAction("cart");
        }

        [Authorize]
        public async Task<IActionResult> Cart()
        {
            return View(await salesService.GetCurrentCartAsync(User));
        }

        [Authorize,HttpPost]
        public async Task<IActionResult> CheckOut()
        {
            var result = await salesService.CheckOutAsync(User);
            if (!result.IsSuccess)
            {
                TempData["Errors"] = result.Errors;
            }
            return RedirectToAction("cart");
        }
    }
}
