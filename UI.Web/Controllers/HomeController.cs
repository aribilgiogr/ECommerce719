using Core.Abstracts.IServices;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using UI.Web.Models;

namespace UI.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IStoreService storeService;

        public HomeController(IStoreService storeService)
        {
            this.storeService = storeService;
        }

        public IActionResult Index()
        {
            var model = new HomeIndexViewModel
            {
                FeaturedProducts = storeService.GetProducts().Take(3)
            };
            return View(model);
        }

        public async Task<IActionResult> ProductDetails(string slug)
        {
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

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Shop()
        {
            return View(storeService.GetProducts());
        }
    }
}
