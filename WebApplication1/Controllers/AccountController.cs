using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Entities;
using WebApplication1.Models.ViewModels;

namespace WebApplication1.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<Librarain> _userManager;
        private readonly SignInManager<Librarain> _signInManager;

        public AccountController(UserManager<Librarain> userManager, SignInManager<Librarain> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }


        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(UserRegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var librarian = new Librarain
                {
                    UserName = model.Email,
                    Email    = model.Email,
                    FullName = model.FullName
                };

                var result = _userManager.CreateAsync(librarian, model.Password).Result;

                if (result.Succeeded)
                {
                    _signInManager.SignInAsync(librarian, isPersistent: false).Wait();
                    return RedirectToAction("Index", "Home");
                }

                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
            }

            return View("Register",model);
        }


        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(UserLoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = _signInManager
                    .PasswordSignInAsync(model.Email, model.Password, isPersistent: false, lockoutOnFailure: false)
                    .Result;

                if (result.Succeeded)
                    return RedirectToAction("Index", "Home");

                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            }

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            _signInManager.SignOutAsync().Wait();
            return RedirectToAction("Index", "Home");
        }
    }
}
