using Microsoft.AspNetCore.Mvc;

namespace UI.Web.Controllers
{
    public class ShopController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
