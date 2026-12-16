using Core.Abstracts.IServices;
using Core.Concretes.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UI.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService auth;

        public AccountController(IAuthService auth)
        {
            this.auth = auth;
        }

        // Profil Alanı
        [Authorize]
        public async Task<IActionResult> Index() => View(await auth.GetProfileAsync(User));

        public IActionResult Login() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto model)
        {
            if (ModelState.IsValid)
            {
                var reply = await auth.LoginAsync(model);
                if (reply.IsSuccess)
                {
                    return Redirect("/");
                }
                foreach (var err in reply.Errors ?? [])
                {
                    ModelState.AddModelError(string.Empty, err);
                }
            }
            return View(model);
        }

        public IActionResult RegisterCustomer() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterCustomer(RegisterCustomerDto model)
        {
            if (ModelState.IsValid)
            {
                var reply = await auth.RegisterCustomerAsync(model);
                if (reply.IsSuccess)
                {
                    return Redirect("/");
                }
                foreach (var err in reply.Errors ?? [])
                {
                    ModelState.AddModelError(string.Empty, err);
                }
            }
            return View(model);
        }

        public IActionResult RegisterStore() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterStore(RegisterStoreDto model)
        {
            if (ModelState.IsValid)
            {
                var reply = await auth.RegisterStoreAsync(model);
                if (reply.IsSuccess)
                {
                    return Redirect("/");
                }
                foreach (var err in reply.Errors ?? [])
                {
                    ModelState.AddModelError(string.Empty, err);
                }
            }
            return View(model);
        }


        [Authorize, HttpPost]
        public async Task<IActionResult> Logout()
        {
            await auth.LogoutAsync();
            return Redirect("/");
        }
    }
}
