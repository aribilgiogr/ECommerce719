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

        public IActionResult ProductDetails(string slug)
        {
            var model = storeService.GetProductAsync(slug);
            if (model != null)
            {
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
    }
}
